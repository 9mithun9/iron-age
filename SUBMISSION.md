# Submission Guide

## Quick Build & Test

```bash
# Build the solution
dotnet restore
dotnet build

# Run all tests (40+ tests should pass)
dotnet test

# Run demo
dotnet run --project src/OldPhonePad/OldPhonePad.csproj
```

## Git Setup & Push

```bash
# Stage all files
git add .

# Commit
git commit -m "Add Old Phone Keypad Decoder solution"

# Create GitHub repo and push
git remote add origin https://github.com/YOUR_USERNAME/iron-age.git
git push -u origin main
```

## Email Template

**Subject:** Re: C# Coding Challenge - Junior Software Engineer

Hi Iron Software Team,

Thank you for the opportunity! I'm pleased to submit my solution.

**GitHub Repository:** [YOUR_REPO_URL]

**Key Highlights:**
- Production-ready C# implementation
- 40+ comprehensive unit tests (all passing)
- Full XML documentation
- Clean architecture with proper error handling

**AI Transparency:**
- Tool: Claude 3.5 Sonnet
- Core algorithm design (Dictionary, modulo cycling, StringBuilder) was my approach
- AI used to accelerate implementation and testing
- Full details in `AI_PROMPT.md`

**Mystery Example Solved:** `"8 88777444666*664#"` → `"TURING"`

Best regards,
Mehedi Hasan Mithun
