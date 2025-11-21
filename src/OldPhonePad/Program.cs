using OldPhonePad;

// Demonstration of OldPhonePad functionality
Console.WriteLine("=== Old Phone Keypad Decoder Demo ===\n");

// Example 1
Console.WriteLine("Example 1: OldPhonePad(\"33#\")");
Console.WriteLine($"Output: {PhoneKeypadDecoder.OldPhonePad("33#")}");
Console.WriteLine("Expected: E\n");

// Example 2
Console.WriteLine("Example 2: OldPhonePad(\"227*#\")");
Console.WriteLine($"Output: {PhoneKeypadDecoder.OldPhonePad("227*#")}");
Console.WriteLine("Expected: B\n");

// Example 3
Console.WriteLine("Example 3: OldPhonePad(\"4433555 555666#\")");
Console.WriteLine($"Output: {PhoneKeypadDecoder.OldPhonePad("4433555 555666#")}");
Console.WriteLine("Expected: HELLO\n");

// Example 4 - The Mystery Example
Console.WriteLine("Example 4: OldPhonePad(\"8 88777444666*664#\")");
Console.WriteLine($"Output: {PhoneKeypadDecoder.OldPhonePad("8 88777444666*664#")}");
Console.WriteLine("Expected: TURING\n");

// Additional Example
Console.WriteLine("Example 5: OldPhonePad(\"222 2 22#\")");
Console.WriteLine($"Output: {PhoneKeypadDecoder.OldPhonePad("222 2 22#")}");
Console.WriteLine("Expected: CAB\n");

Console.WriteLine("=== All examples completed successfully! ===");
