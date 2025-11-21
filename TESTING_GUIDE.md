# Testing Guide

## Prerequisites

Ensure you have .NET 8.0 SDK or later installed:

```bash
# Check .NET version
dotnet --version
```

If not installed, download from: https://dotnet.microsoft.com/download

---

## Quick Test (All Steps)

```bash
# Navigate to project directory
cd "c:\Users\Sagarika Rahman\Documents\iron-age"

# 1. Restore dependencies
dotnet restore

# 2. Build the solution
dotnet build

# 3. Run all tests
dotnet test

# 4. Run the demo application
dotnet run --project src/OldPhonePad/OldPhonePad.csproj
```

---

## Step-by-Step Testing

### 1️⃣ **Restore NuGet Packages**

```bash
dotnet restore
```

**Expected Output:**
```
Determining projects to restore...
Restored c:\Users\Sagarika Rahman\Documents\iron-age\src\OldPhonePad\OldPhonePad.csproj
Restored c:\Users\Sagarika Rahman\Documents\iron-age\tests\OldPhonePad.Tests\OldPhonePad.Tests.csproj
```

---

### 2️⃣ **Build the Solution**

```bash
dotnet build
```

**Expected Output:**
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

If you see errors, they'll be listed here.

---

### 3️⃣ **Run All Unit Tests**

```bash
dotnet test
```

**Expected Output:**
```
Passed!  - Failed:     0, Passed:    40, Skipped:     0, Total:    40
```

All **40+ tests** should pass! ✅

---

### 4️⃣ **Run Tests with Detailed Output**

```bash
dotnet test --logger "console;verbosity=detailed"
```

**Expected Output:**
```
Passed OldPhonePad_SingleLetter_ReturnsCorrectLetter [< 1 ms]
Passed OldPhonePad_DoublePressOnSameKey_ReturnsSecondLetter [< 1 ms]
Passed OldPhonePad_TriplePressOnSameKey_ReturnsThirdLetter [< 1 ms]
Passed OldPhonePad_Example1_ReturnsE [< 1 ms]
...
```

You'll see each test pass individually.

---

### 5️⃣ **Run the Demo Application**

```bash
dotnet run --project src/OldPhonePad/OldPhonePad.csproj
```

**Expected Output:**
```
=== Old Phone Keypad Decoder Demo ===

Example 1: OldPhonePad("33#")
Output: E
Expected: E

Example 2: OldPhonePad("227*#")
Output: B
Expected: B

Example 3: OldPhonePad("4433555 555666#")
Output: HELLO
Expected: HELLO

Example 4: OldPhonePad("8 88777444666*664#")
Output: TURING
Expected: TURING

Example 5: OldPhonePad("222 2 22#")
Output: CAB
Expected: CAB

=== All examples completed successfully! ===
```

All examples should match! ✅

---

## Advanced Testing

### Run Specific Tests

```bash
# Run only tests matching a filter
dotnet test --filter "FullyQualifiedName~Backspace"

# Run a specific test
dotnet test --filter "FullyQualifiedName~OldPhonePad_Example1_ReturnsE"
```

### Generate Code Coverage

```bash
dotnet test --collect:"XPlat Code Coverage"
```

Coverage report will be generated in `TestResults/` directory.

### Build in Release Mode

```bash
dotnet build --configuration Release
dotnet test --configuration Release
```

---

## Verifying Test Results

### ✅ Success Indicators

1. **Build Output:**
   - `Build succeeded.`
   - `0 Error(s)`
   - `0 Warning(s)` (ideally)

2. **Test Output:**
   - `Passed!`
   - `Failed: 0`
   - `Passed: 40+`
   - All test names listed with `Passed`

3. **Demo Output:**
   - All examples show `Output:` matching `Expected:`
   - "All examples completed successfully!"

### ❌ Failure Indicators

If you see:
- `Build FAILED`
- `Failed: X` where X > 0
- Output doesn't match Expected
- Exception messages

Then something needs fixing.

---

## Test Categories

The 40+ tests cover:

### 1. **Basic Functionality** (4 tests)
- Single letter
- Double press
- Triple press
- Example from problem statement

### 2. **Multiple Characters** (4 tests)
- Different keys in sequence
- HELLO example
- Complex sequences
- All keys A-Z

### 3. **Backspace Operations** (5 tests)
- Basic backspace
- Backspace removes character
- Multiple backspaces
- Backspace on empty string
- Backspace cancels pending sequence

### 4. **Space/Pause Handling** (4 tests)
- Space allows same key twice
- Multiple spaces
- Space at beginning
- Space at end

### 5. **Character Cycling** (3 tests)
- Key 2 cycles (A→B→C→A)
- Key 7 cycles (P→Q→R→S→P)
- Key 9 cycles (W→X→Y→Z→W)

### 6. **Special Keys** (3 tests)
- Key 0 (space)
- Key 1 (punctuation)
- Words with spaces

### 7. **Edge Cases & Error Handling** (5 tests)
- Empty input with send
- Null input throws exception
- Input without send throws exception
- Empty string throws exception
- Invalid character throws exception

### 8. **Real-World Scenarios** (8 tests)
- HELLO
- TURING (mystery example)
- CAB
- HI, YES, NO
- Correcting typos
- Long sequences

### 9. **Performance Tests** (2 tests)
- Long sequences
- Very long messages

---

## Manual Testing

You can also test manually by modifying [Program.cs](src/OldPhonePad/Program.cs):

```csharp
using OldPhonePad;

// Try your own examples
Console.WriteLine(PhoneKeypadDecoder.OldPhonePad("999#"));  // Should print "W"
Console.WriteLine(PhoneKeypadDecoder.OldPhonePad("44 444#"));  // Should print "HI"
```

Then run:
```bash
dotnet run --project src/OldPhonePad/OldPhonePad.csproj
```

---

## Using Visual Studio

### Option 1: Visual Studio 2022

1. **Open Solution**
   - Double-click `OldPhonePad.sln`
   - Or: File → Open → Project/Solution → Select `OldPhonePad.sln`

2. **Build**
   - Press `Ctrl+Shift+B`
   - Or: Build → Build Solution

3. **Run Tests**
   - Press `Ctrl+R, A`
   - Or: Test → Run All Tests
   - View results in Test Explorer

4. **Run Demo**
   - Right-click `OldPhonePad` project → Set as Startup Project
   - Press `F5` or `Ctrl+F5`

### Option 2: Visual Studio Code

1. **Open Folder**
   - File → Open Folder → Select `iron-age` folder

2. **Install Extensions**
   - Install "C# Dev Kit" extension

3. **Build & Test**
   - Open terminal (`` Ctrl+` ``)
   - Run commands listed at the top of this guide

4. **Run Demo**
   - Terminal → `dotnet run --project src/OldPhonePad/OldPhonePad.csproj`

### Option 3: JetBrains Rider

1. **Open Solution**
   - File → Open → Select `OldPhonePad.sln`

2. **Build**
   - `Ctrl+Shift+F9`

3. **Run Tests**
   - Right-click test project → Run Unit Tests

4. **Run Demo**
   - Select `OldPhonePad` configuration → Run

---

## Troubleshooting

### Issue: `dotnet: command not found`

**Solution:** Install .NET 8.0 SDK from https://dotnet.microsoft.com/download

### Issue: Build fails with restore errors

**Solution:**
```bash
dotnet clean
dotnet restore
dotnet build
```

### Issue: Tests fail

**Check:**
1. Did the build succeed?
2. Are you in the correct directory?
3. Is .NET 8.0 or later installed?

**Debug:**
```bash
dotnet test --logger "console;verbosity=detailed"
```

This shows which specific test failed and why.

### Issue: Demo doesn't run

**Check:**
```bash
# Ensure project builds first
dotnet build src/OldPhonePad/OldPhonePad.csproj

# Then run
dotnet run --project src/OldPhonePad/OldPhonePad.csproj
```

---

## CI/CD Testing (GitHub Actions)

If you want to add automated testing on GitHub:

Create `.github/workflows/dotnet.yml`:

```yaml
name: .NET

on: [push, pull_request]

jobs:
  build:
    runs-on: ubuntu-latest

    steps:
    - uses: actions/checkout@v3

    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: 8.0.x

    - name: Restore dependencies
      run: dotnet restore

    - name: Build
      run: dotnet build --no-restore

    - name: Test
      run: dotnet test --no-build --verbosity normal
```

This will automatically test your code on every push to GitHub.

---

## Ready to Submit?

Before submitting to Iron Software, ensure:

✅ `dotnet build` succeeds with 0 errors
✅ `dotnet test` shows all tests passed
✅ `dotnet run` demo shows correct output
✅ Code is committed to Git
✅ Pushed to GitHub

Then you're ready to share your repository! 🚀

---

## Quick Reference

| Command | Purpose |
|---------|---------|
| `dotnet restore` | Download dependencies |
| `dotnet build` | Compile the project |
| `dotnet test` | Run all unit tests |
| `dotnet run --project src/OldPhonePad/OldPhonePad.csproj` | Run demo |
| `dotnet test --logger "console;verbosity=detailed"` | Detailed test output |
| `dotnet clean` | Remove build artifacts |
| `dotnet build --configuration Release` | Production build |

---

**Happy Testing! 🧪✨**
