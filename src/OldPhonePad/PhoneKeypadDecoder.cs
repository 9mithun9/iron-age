using System.Text;

namespace OldPhonePad;

/// <summary>
/// Provides functionality to decode input from an old-style phone keypad into text.
/// </summary>
/// <remarks>
/// This decoder simulates the T9-style text input used on old mobile phones,
/// where each numeric key could represent multiple letters by pressing it multiple times.
/// A space character indicates a pause between key presses, and the asterisk (*) acts as backspace.
/// </remarks>
public static class PhoneKeypadDecoder
{
    /// <summary>
    /// Mapping of each phone key to its corresponding letters.
    /// </summary>
    /// <remarks>
    /// - Keys 2-9 map to letters (as labeled on old phone keypads)
    /// - Key 0 maps to space
    /// - Key 1 maps to punctuation marks
    /// - The asterisk (*) is used for backspace
    /// - The hash (#) is used as the send/submit command
    /// </remarks>
    private static readonly Dictionary<char, string> KeypadMapping = new()
    {
        { '0', " " },
        { '1', "&'(" },
        { '2', "ABC" },
        { '3', "DEF" },
        { '4', "GHI" },
        { '5', "JKL" },
        { '6', "MNO" },
        { '7', "PQRS" },
        { '8', "TUV" },
        { '9', "WXYZ" }
    };

    /// <summary>
    /// Decodes a sequence of old phone keypad input into the corresponding text output.
    /// </summary>
    /// <param name="input">
    /// The input string representing keypad button presses.
    /// Must end with '#' to indicate the send command.
    /// Use space to separate multiple characters from the same key.
    /// Use '*' to delete the previous character (backspace).
    /// </param>
    /// <returns>
    /// The decoded text string.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the input is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when the input doesn't end with '#' or contains invalid characters.
    /// </exception>
    /// <example>
    /// <code>
    /// string result1 = PhoneKeypadDecoder.OldPhonePad("33#");
    /// // Returns: "E"
    ///
    /// string result2 = PhoneKeypadDecoder.OldPhonePad("227*#");
    /// // Returns: "B"
    ///
    /// string result3 = PhoneKeypadDecoder.OldPhonePad("4433555 555666#");
    /// // Returns: "HELLO"
    /// </code>
    /// </example>
    public static string OldPhonePad(string input)
    {
        // Input validation
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input), "Input cannot be null.");
        }

        if (string.IsNullOrEmpty(input) || input[^1] != '#')
        {
            throw new ArgumentException("Input must end with '#' character.", nameof(input));
        }

        // Remove the trailing '#' as it's just the send command
        string inputWithoutSend = input[..^1];

        var result = new StringBuilder();
        var currentSequence = new StringBuilder();
        char? lastKey = null;

        for (int i = 0; i < inputWithoutSend.Length; i++)
        {
            char currentChar = inputWithoutSend[i];

            // Handle space - it's a pause, so process the current sequence
            if (currentChar == ' ')
            {
                if (currentSequence.Length > 0 && lastKey.HasValue)
                {
                    AppendDecodedCharacter(result, lastKey.Value, currentSequence.Length);
                    currentSequence.Clear();
                    lastKey = null;
                }
                continue;
            }

            // Handle backspace
            if (currentChar == '*')
            {
                // Clear any pending sequence first
                if (currentSequence.Length > 0)
                {
                    currentSequence.Clear();
                    lastKey = null;
                }
                // Then remove the last character from the result
                else if (result.Length > 0)
                {
                    result.Length--;
                }
                continue;
            }

            // Handle digit keys
            if (char.IsDigit(currentChar))
            {
                // If this is a different key than the last one, process the previous sequence
                if (lastKey.HasValue && lastKey.Value != currentChar)
                {
                    AppendDecodedCharacter(result, lastKey.Value, currentSequence.Length);
                    currentSequence.Clear();
                }

                // Add to the current sequence
                currentSequence.Append(currentChar);
                lastKey = currentChar;
            }
            else
            {
                throw new ArgumentException($"Invalid character '{currentChar}' at position {i}. Only digits, space, *, and # are allowed.", nameof(input));
            }
        }

        // Process any remaining sequence
        if (currentSequence.Length > 0 && lastKey.HasValue)
        {
            AppendDecodedCharacter(result, lastKey.Value, currentSequence.Length);
        }

        return result.ToString();
    }

    /// <summary>
    /// Appends the decoded character to the result based on the key and press count.
    /// </summary>
    /// <param name="result">The StringBuilder to append the character to.</param>
    /// <param name="key">The key that was pressed.</param>
    /// <param name="pressCount">The number of times the key was pressed.</param>
    private static void AppendDecodedCharacter(StringBuilder result, char key, int pressCount)
    {
        if (!KeypadMapping.TryGetValue(key, out string? letters))
        {
            throw new InvalidOperationException($"Key '{key}' is not mapped to any characters.");
        }

        if (letters.Length == 0)
        {
            return;
        }

        // Use modulo to cycle through the available letters
        // Subtract 1 because pressing once (pressCount=1) should give the first letter (index 0)
        int index = (pressCount - 1) % letters.Length;
        result.Append(letters[index]);
    }
}
