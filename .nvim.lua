-- sharpfy neovim integration
-- Auto-loaded via exrc (vim.opt.exrc = true)
-- Keybindings under <leader>sp (sharpfy) to avoid LazyVim <leader>s conflicts

local function get_exercise_num()
  local path = vim.fn.expand("%:p")
  return path:match("/exercises/(%d+)_")
end

local function get_project_root()
  return vim.fn.fnamemodify(vim.fn.findfile(".nvim.lua", vim.fn.expand("%:p:h") .. ";"), ":p:h")
end

local function run_test()
  local num = get_exercise_num()
  if not num then
    vim.notify("Not in a sharpfy exercise directory", vim.log.levels.WARN)
    return
  end

  local root = get_project_root()
  local cmd = "make test P=" .. num
  Snacks.terminal.open(cmd, { cwd = root, interactive = false })
end

local function reset_exercise()
  local num = get_exercise_num()
  if not num then
    vim.notify("Not in a sharpfy exercise directory", vim.log.levels.WARN)
    return
  end

  local root = get_project_root()
  local cmd = root .. "/bin/sharpfy start " .. num
  vim.fn.system(cmd)
  vim.cmd("edit!")
  vim.notify("Reset exercise " .. num .. " to template")
end

local function show_problem()
  local num = get_exercise_num()
  if not num then
    vim.notify("Not in a sharpfy exercise directory", vim.log.levels.WARN)
    return
  end

  local root = get_project_root()
  local pattern = root .. "/exercises/" .. num .. "_*/problem.md"
  local files = vim.fn.glob(pattern, false, true)
  if #files > 0 then
    vim.cmd("edit " .. files[1])
  end
end

local function show_hint()
  local num = get_exercise_num()
  if not num then
    vim.notify("Not in a sharpfy exercise directory", vim.log.levels.WARN)
    return
  end

  local root = get_project_root()
  local cmd = root .. "/bin/sharpfy hint " .. num
  local output = vim.fn.system(cmd)
  vim.notify(output, vim.log.levels.INFO)
end

local function build_exercise()
  local num = get_exercise_num()
  if not num then
    error("Not in a sharpfy exercise directory (path: " .. vim.fn.expand("%:p") .. ")")
  end

  local root = get_project_root()
  local padded = string.format("%02d", tonumber(num))
  local dirs = vim.fn.glob(root .. "/exercises/" .. padded .. "_*", false, true)
  if #dirs == 0 then
    error("Exercise " .. num .. " not found")
  end
  local exercise_dir = dirs[1]
  local build_dir = root .. "/.build"

  vim.fn.mkdir(build_dir, "p")
  local csproj = build_dir .. "/sharpfy.csproj"

  -- Generate csproj that references source files at their real paths
  -- so the PDB records the actual file locations for debugger breakpoints
  local csproj_content = string.format([[<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net9.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="%s/include/Sharpfy.cs" />
    <Compile Include="%s/Solution.cs" />
    <Compile Include="%s/Test.cs" />
  </ItemGroup>
</Project>]], root, exercise_dir, exercise_dir)
  vim.fn.writefile(vim.split(csproj_content, "\n"), csproj)

  local build_output = vim.fn.system("dotnet build " .. csproj .. " -c Debug -nologo -v q 2>&1")
  local dll = build_dir .. "/bin/Debug/net9.0/sharpfy.dll"
  if vim.fn.filereadable(dll) ~= 1 then
    error("Build failed:\n" .. build_output)
  end

  return dll, num, exercise_dir
end

local function debug_exercise()
  local ok, err = pcall(function()
    local dll, num = build_exercise()
    local root = get_project_root()
    vim.notify("Launching debugger for exercise " .. num, vim.log.levels.INFO)

    local dap = require("dap")
    dap.run({
      type = "coreclr",
      name = "sharpfy exercise " .. num,
      request = "launch",
      program = dll,
      cwd = root .. "/.build",
      stopAtEntry = true,
    })
  end)

  if not ok then
    vim.notify("Debug error: " .. tostring(err), vim.log.levels.ERROR)
  end
end

local function open_exercise(num)
  if not num then
    vim.ui.input({ prompt = "Exercise number: " }, function(input)
      if not input or input == "" then return end
      open_exercise(input)
    end)
    return
  end

  num = string.format("%02d", tonumber(num))
  local root = get_project_root()
  local dirs = vim.fn.glob(root .. "/exercises/" .. num .. "_*", false, true)
  if #dirs == 0 then
    vim.notify("Exercise " .. num .. " not found", vim.log.levels.WARN)
    return
  end

  local dir = dirs[1]
  local problem_path = dir .. "/problem.md"
  local solution_path = dir .. "/Solution.cs"
  local test_path = dir .. "/Test.cs"

  for _, f in ipairs({ problem_path, solution_path, test_path }) do
    if vim.fn.filereadable(f) ~= 1 then
      vim.notify("Missing: " .. f, vim.log.levels.ERROR)
      return
    end
  end

  local sr = vim.opt.splitright:get()
  local sb = vim.opt.splitbelow:get()
  vim.opt.splitright = true
  vim.opt.splitbelow = true

  vim.cmd("only")
  vim.cmd("edit " .. vim.fn.fnameescape(problem_path))
  vim.cmd("vsplit " .. vim.fn.fnameescape(solution_path))
  vim.cmd("wincmd h")
  vim.cmd("split " .. vim.fn.fnameescape(test_path))
  vim.cmd("wincmd l")

  vim.opt.splitright = sr
  vim.opt.splitbelow = sb
end

vim.api.nvim_create_user_command("Sharpfy", function(opts)
  open_exercise(opts.args)
end, { nargs = 1, desc = "Open exercise layout by number" })

vim.keymap.set("n", "<leader>spo", function() open_exercise() end, { desc = "Open exercise layout", buffer = false })
vim.keymap.set("n", "<leader>spt", run_test, { desc = "Run tests", buffer = false })
vim.keymap.set("n", "<leader>spr", reset_exercise, { desc = "Reset to template", buffer = false })
vim.keymap.set("n", "<leader>spp", show_problem, { desc = "Read problem", buffer = false })
vim.keymap.set("n", "<leader>sph", show_hint, { desc = "Show hint", buffer = false })
vim.keymap.set("n", "<leader>spd", debug_exercise, { desc = "Debug exercise", buffer = false })

-- Register DAP configuration so <leader>dc (dap.continue) works for .cs files
local dap_ok, dap = pcall(require, "dap")
if dap_ok then
  dap.configurations.cs = {
    {
      type = "coreclr",
      name = "sharpfy exercise",
      request = "launch",
      program = function()
        local dll = build_exercise()
        return dll
      end,
      cwd = function()
        return get_project_root() .. "/.build"
      end,
      stopAtEntry = true,
    },
  }
end

local ok, wk = pcall(require, "which-key")
if ok then
  wk.add({
    { "<leader>sp", group = "sharpfy", icon = "🔷" },
    { "<leader>spo", open_exercise, desc = "Open exercise layout" },
    { "<leader>spt", run_test, desc = "Run tests" },
    { "<leader>spr", reset_exercise, desc = "Reset to template" },
    { "<leader>spp", show_problem, desc = "Read problem" },
    { "<leader>sph", show_hint, desc = "Show hint" },
    { "<leader>spd", debug_exercise, desc = "Debug exercise" },
  })
end
