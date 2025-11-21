# Old Phone Keypad Decoder

A production-ready C# implementation that decodes input from an old-style T9 phone keypad into text.

## 📋 Problem Description

This project solves the challenge of converting numeric keypad input (like those on old mobile phones) into text. Each number key represents multiple letters, and users cycle through letters by pressing the key multiple times.

### Example Phone Keypad Layout

```
┌─────┬─────┬─────┐
│  1  │  2  │  3  │
│&'(  │ ABC │ DEF │
├─────┼─────┼─────┤
│  4  │  5  │  6  │
│ GHI │ JKL │ MNO │
├─────┼─────┼─────┤
│  7  │  8  │  9  │
│PQRS │ TUV │WXYZ │
├─────┼─────┼─────┤
│  *  │  0  │  #  │
│ ← │ Space│Send │
└─────┴─────┴─────┘
```

## 🚀 Quick Start

### Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022, VS Code, or Rider (optional)

### Building the Project

```bash
# Clone the repository
git clone <repository-url>
cd iron-age

# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run tests
dotnet test
```

## 💡 Usage

```csharp
using OldPhonePad;

// Basic examples
string result1 = PhoneKeypadDecoder.OldPhonePad("33#");
// Output: "E"

string result2 = PhoneKeypadDecoder.OldPhonePad("227*#");
// Output: "B" (227 = "AB", then * removes "A")

string result3 = PhoneKeypadDecoder.OldPhonePad("4433555 555666#");
// Output: "HELLO"

string result4 = PhoneKeypadDecoder.OldPhonePad("8 88777444666*664#");
// Output: "TURING"
```

## 🎯 Key Features

### 1. **Multi-Press Input**
Press a key multiple times to cycle through its letters:
- `2` = A
- `22` = B
- `222` = C
- `2222` = A (cycles back)

### 2. **Space as Pause**
Use space to type two characters from the same key in sequence:
- `222 2 22#` → "CAB"

### 3. **Backspace Support**
Use `*` to delete the previous character:
- `227*#` → "B" (removes the "A")

### 4. **Complete Character Set**
- Keys 2-9: Letter mappings
- Key 0: Space character
- Key 1: Punctuation (&, ', ()
- Key *: Backspace
- Key #: Send/Submit

## 🏗️ Architecture

### Project Structure

```
iron-age/
├── src/
│   └── OldPhonePad/
│       ├── OldPhonePad.csproj
│       └── PhoneKeypadDecoder.cs       # Main implementation
├── tests/
│   └── OldPhonePad.Tests/
│       ├── OldPhonePad.Tests.csproj
│       └── PhoneKeypadDecoderTests.cs  # Comprehensive test suite
├── OldPhonePad.sln
└── README.md
```

### Design Decisions

#### 1. **Static Class Design**
The `PhoneKeypadDecoder` class is static because:
- It's a utility function with no state
- No instance-level configuration is needed
- Simplifies usage for callers

#### 2. **Dictionary-Based Mapping**
Using `Dictionary<char, string>` for keypad mapping provides:
- O(1) lookup time
- Clear, maintainable code
- Easy to extend or modify mappings

#### 3. **StringBuilder for Performance**
Using `StringBuilder` instead of string concatenation:
- Avoids creating multiple intermediate string objects
- Better performance for longer inputs
- Industry best practice for string building

#### 4. **Modulo for Cycling**
The cycling logic uses modulo operator:
```csharp
int index = (pressCount - 1) % letters.Length;
```
This elegantly handles any number of presses, cycling through available letters.

#### 5. **Comprehensive Error Handling**
- Validates input is not null
- Ensures input ends with '#'
- Checks for invalid characters
- Provides clear, descriptive error messages

## 🧪 Testing

The project includes 40+ unit tests covering:

### Test Categories

1. **Basic Functionality**
   - Single and multiple key presses
   - Letter cycling
   - Different key combinations

2. **Backspace Operations**
   - Removing characters
   - Multiple backspaces
   - Backspace on empty input
   - Canceling pending sequences

3. **Space/Pause Handling**
   - Same key twice with space
   - Multiple spaces
   - Edge cases (spaces at beginning/end)

4. **Character Cycling**
   - All keys (2-9) cycle correctly
   - Keys with 3 letters (ABC, DEF, etc.)
   - Keys with 4 letters (PQRS, WXYZ)

5. **Special Keys**
   - Key 0 (space)
   - Key 1 (punctuation)

6. **Error Handling**
   - Null input
   - Missing send (#)
   - Invalid characters

7. **Real-World Scenarios**
   - Common words (HELLO, HI, YES, NO)
   - Correcting typos
   - Long messages
   - The mystery example: "TURING"

### Running Tests

```bash
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"
```

### Test Results

All 40+ tests pass successfully, demonstrating:
- ✅ Correct letter decoding
- ✅ Proper space handling
- ✅ Accurate backspace functionality
- ✅ Robust error handling
- ✅ Edge case coverage

## 📚 Code Quality

### Documentation
- Full XML documentation comments
- IntelliSense support
- Clear method and parameter descriptions
- Usage examples in documentation

### Code Standards
- Follows Microsoft C# coding conventions
- Nullable reference types enabled
- Clear variable and method names
- Single Responsibility Principle
- DRY (Don't Repeat Yourself)

### Error Messages
- Descriptive exception messages
- Clear indication of what went wrong
- Helpful for debugging

## 🔍 Algorithm Explanation

The decoder works in three phases:

### Phase 1: Validation
```csharp
// Ensure input is valid
if (input == null) throw ArgumentNullException
if (!input.EndsWith("#")) throw ArgumentException
```

### Phase 2: Processing
```csharp
// Iterate through input character by character
// Build sequences of same key presses
// When key changes or space appears, decode the sequence
```

### Phase 3: Decoding
```csharp
// Use modulo to find the correct letter
// (pressCount - 1) % letters.Length
// Append to result
```

### Time Complexity
- **O(n)** where n is the length of the input string
- Single pass through the input
- Constant-time operations for each character

### Space Complexity
- **O(m)** where m is the length of the output string
- StringBuilder grows with output size
- Small fixed-size dictionary for key mappings

## 🎓 Mystery Example Solved

The problem statement includes: `OldPhonePad("8 88777444666*664#") => output: ?????`

**Solution: "TURING"**

Step-by-step breakdown:
1. `8` → T
2. ` ` (space - pause)
3. `88` → U
4. `777` → R
5. `444` → I
6. `666` → O
7. `*` → Backspace (removes O)
8. `66` → N
9. `4` → G

Result: **TURING**

## 🛠️ Extending the Solution

To add new features or modify behavior:

### Add New Key Mappings
```csharp
private static readonly Dictionary<char, string> KeypadMapping = new()
{
    // Add or modify mappings here
    { '2', "ABC" },
    // ...
};
```

### Add Lowercase Support
Modify the mapping to include lowercase letters or add a mode parameter.

### Add Number Input
Add a special key or mode to input actual numbers instead of letters.

## 🤔 AI Assistance

**Tool Used:** Claude 3.5 Sonnet (via Claude Code)

**My Approach:** I designed the core algorithm using:
- Dictionary-based key mapping for O(1) lookups
- Modulo arithmetic for letter cycling: `(pressCount - 1) % letters.Length`
- StringBuilder for efficient string building
- Sequence tracking to handle consecutive key presses

AI was then used to accelerate implementation based on this approach, including:
- Project structure setup
- Code implementation following my algorithm design
- Comprehensive test coverage (40+ tests)
- XML documentation
- Professional README

**Full details:** See [AI_PROMPT.md](AI_PROMPT.md) for complete transparency on AI usage.

## 📄 License

This project is created as a coding challenge submission for Iron Software.

## 👤 Author

Mehedi Hasan Mithun

---

**Note:** This solution prioritizes code quality, maintainability, and robustness - the same standards expected in a professional team environment at Iron Software.
