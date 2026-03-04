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

local ok, wk = pcall(require, "which-key")
if ok then
  wk.add({
    { "<leader>sp", group = "sharpfy", icon = "🔷" },
    { "<leader>spo", open_exercise, desc = "Open exercise layout" },
    { "<leader>spt", run_test, desc = "Run tests" },
    { "<leader>spr", reset_exercise, desc = "Reset to template" },
    { "<leader>spp", show_problem, desc = "Read problem" },
    { "<leader>sph", show_hint, desc = "Show hint" },
  })
end
