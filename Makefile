BUILD  = $(shell pwd)/.build
ROOT   = $(shell pwd)
CSPROJ = $(BUILD)/sharpfy.csproj

# Ensure temp project exists
$(CSPROJ):
	@mkdir -p $(BUILD)
	@printf '<Project Sdk="Microsoft.NET.Sdk">\n  <PropertyGroup>\n    <OutputType>Exe</OutputType>\n    <TargetFramework>net9.0</TargetFramework>\n    <ImplicitUsings>enable</ImplicitUsings>\n    <Nullable>enable</Nullable>\n  </PropertyGroup>\n</Project>\n' > $(CSPROJ)

# Run tests for an exercise: make test P=01
test: $(CSPROJ)
	@if [ -z "$(P)" ]; then echo "Usage: make test P=01"; exit 1; fi
	@dir=$$(find exercises -maxdepth 1 -name "$(P)_*" -type d 2>/dev/null | head -1); \
	if [ -z "$$dir" ]; then echo "Exercise $(P) not found"; exit 1; fi; \
	echo "\033[1m$$dir\033[0m"; \
	rm -f $(BUILD)/*.cs; \
	cp $(ROOT)/include/Sharpfy.cs "$$dir/Solution.cs" "$$dir/Test.cs" $(BUILD)/; \
	dotnet run --project $(CSPROJ) 2>&1

# Run all tests
test-all: $(CSPROJ)
	@pass=0; fail=0; skip=0; \
	for dir in exercises/*/; do \
		[ -d "$$dir" ] || continue; \
		name=$$(basename "$$dir"); \
		rm -f $(BUILD)/*.cs; \
		cp $(ROOT)/include/Sharpfy.cs $${dir}Solution.cs $${dir}Test.cs $(BUILD)/ 2>/dev/null; \
		if dotnet build $(CSPROJ) -nologo -v q > /dev/null 2>&1; then \
			if dotnet run --project $(CSPROJ) --no-build > /dev/null 2>&1; then \
				printf "\033[32m  ✓\033[0m %s\n" "$$name"; \
				pass=$$((pass + 1)); \
			else \
				printf "\033[31m  ✗\033[0m %s\n" "$$name"; \
				fail=$$((fail + 1)); \
			fi; \
		else \
			printf "\033[33m  ○\033[0m %s\n" "$$name"; \
			skip=$$((skip + 1)); \
		fi; \
	done; \
	echo ""; \
	echo "$$pass passed, $$fail failed, $$skip not started"

# Build for debugging: make debug-build P=01
debug-build: $(CSPROJ)
	@if [ -z "$(P)" ]; then echo "Usage: make debug-build P=01"; exit 1; fi
	@dir=$$(find exercises -maxdepth 1 -name "$(P)_*" -type d 2>/dev/null | head -1); \
	if [ -z "$$dir" ]; then echo "Exercise $(P) not found"; exit 1; fi; \
	echo "\033[1m$$dir (debug)\033[0m"; \
	rm -f $(BUILD)/*.cs; \
	cp $(ROOT)/include/Sharpfy.cs "$$dir/Solution.cs" "$$dir/Test.cs" $(BUILD)/; \
	dotnet build $(CSPROJ) -c Debug -nologo -v q 2>&1; \
	echo "$(BUILD)/bin/Debug/net9.0/sharpfy.dll"

# Clean build artifacts
clean:
	rm -rf .build

.PHONY: test test-all debug-build clean
