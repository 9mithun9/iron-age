using Xunit;

namespace OldPhonePad.Tests;

/// <summary>
/// Unit tests for the PhoneKeypadDecoder class.
/// </summary>
public class PhoneKeypadDecoderTests
{
    #region Basic Functionality Tests

    [Fact]
    public void OldPhonePad_SingleLetter_ReturnsCorrectLetter()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("2#");

        // Assert
        Assert.Equal("A", result);
    }

    [Fact]
    public void OldPhonePad_DoublePressOnSameKey_ReturnsSecondLetter()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("22#");

        // Assert
        Assert.Equal("B", result);
    }

    [Fact]
    public void OldPhonePad_TriplePressOnSameKey_ReturnsThirdLetter()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("222#");

        // Assert
        Assert.Equal("C", result);
    }

    [Fact]
    public void OldPhonePad_Example1_ReturnsE()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("33#");

        // Assert
        Assert.Equal("E", result);
    }

    #endregion

    #region Multiple Characters Tests

    [Fact]
    public void OldPhonePad_TwoDifferentKeys_ReturnsTwoLetters()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("23#");

        // Assert
        Assert.Equal("AD", result);
    }

    [Fact]
    public void OldPhonePad_Example4_ReturnsHELLO()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("4433555 555666#");

        // Assert
        Assert.Equal("HELLO", result);
    }

    [Fact]
    public void OldPhonePad_ComplexSequence_ReturnsCorrectText()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("44 444#");

        // Assert
        Assert.Equal("HI", result);
    }

    [Fact]
    public void OldPhonePad_AllKeys_WorksCorrectly()
    {
        // Test that all number keys work
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("2223334445556667777888999#");

        // Assert
        Assert.Equal("ABCDEFGHIJKLMNOPQRSTUVWXYZ", result);
    }

    #endregion

    #region Backspace Tests

    [Fact]
    public void OldPhonePad_Example2_WithBackspace_ReturnsB()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("227*#");

        // Assert
        Assert.Equal("B", result);
    }

    [Fact]
    public void OldPhonePad_BackspaceRemovesLastCharacter()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("222*#");

        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void OldPhonePad_MultipleBackspaces_RemovesMultipleCharacters()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("2223334**#");

        // Assert
        Assert.Equal("A", result);
    }

    [Fact]
    public void OldPhonePad_BackspaceOnEmptyString_DoesNothing()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("*#");

        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void OldPhonePad_BackspaceCancelsPendingSequence()
    {
        // If user is in middle of typing a character and hits backspace,
        // it should cancel that sequence
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("22*3#");

        // Assert
        Assert.Equal("D", result);
    }

    #endregion

    #region Space/Pause Tests

    [Fact]
    public void OldPhonePad_SpaceAllowsSameKeyTwice()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("222 2#");

        // Assert
        Assert.Equal("CA", result);
    }

    [Fact]
    public void OldPhonePad_MultipleSpaces_WorksCorrectly()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("2  2#");

        // Assert
        Assert.Equal("AA", result);
    }

    [Fact]
    public void OldPhonePad_SpaceAtBeginning_IsIgnored()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad(" 2#");

        // Assert
        Assert.Equal("A", result);
    }

    [Fact]
    public void OldPhonePad_SpaceAtEnd_IsIgnored()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("2 #");

        // Assert
        Assert.Equal("A", result);
    }

    #endregion

    #region Cycling Tests

    [Fact]
    public void OldPhonePad_Key2_CyclesThroughABC()
    {
        // Arrange & Act & Assert
        Assert.Equal("A", PhoneKeypadDecoder.OldPhonePad("2#"));
        Assert.Equal("B", PhoneKeypadDecoder.OldPhonePad("22#"));
        Assert.Equal("C", PhoneKeypadDecoder.OldPhonePad("222#"));
        Assert.Equal("A", PhoneKeypadDecoder.OldPhonePad("2222#")); // Cycles back to A
    }

    [Fact]
    public void OldPhonePad_Key7_CyclesThroughPQRS()
    {
        // Arrange & Act & Assert
        Assert.Equal("P", PhoneKeypadDecoder.OldPhonePad("7#"));
        Assert.Equal("Q", PhoneKeypadDecoder.OldPhonePad("77#"));
        Assert.Equal("R", PhoneKeypadDecoder.OldPhonePad("777#"));
        Assert.Equal("S", PhoneKeypadDecoder.OldPhonePad("7777#"));
        Assert.Equal("P", PhoneKeypadDecoder.OldPhonePad("77777#")); // Cycles back to P
    }

    [Fact]
    public void OldPhonePad_Key9_CyclesThroughWXYZ()
    {
        // Arrange & Act & Assert
        Assert.Equal("W", PhoneKeypadDecoder.OldPhonePad("9#"));
        Assert.Equal("X", PhoneKeypadDecoder.OldPhonePad("99#"));
        Assert.Equal("Y", PhoneKeypadDecoder.OldPhonePad("999#"));
        Assert.Equal("Z", PhoneKeypadDecoder.OldPhonePad("9999#"));
        Assert.Equal("W", PhoneKeypadDecoder.OldPhonePad("99999#")); // Cycles back to W
    }

    #endregion

    #region Special Keys Tests

    [Fact]
    public void OldPhonePad_Key0_ReturnsSpace()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("0#");

        // Assert
        Assert.Equal(" ", result);
    }

    [Fact]
    public void OldPhonePad_Key1_ReturnsPunctuation()
    {
        // Arrange & Act & Assert
        Assert.Equal("&", PhoneKeypadDecoder.OldPhonePad("1#"));
        Assert.Equal("'", PhoneKeypadDecoder.OldPhonePad("11#"));
        Assert.Equal("(", PhoneKeypadDecoder.OldPhonePad("111#"));
    }

    [Fact]
    public void OldPhonePad_WordsWithSpaces_WorksCorrectly()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("44330555555666#");

        // Assert
        Assert.Equal("HE LLO", result);
    }

    #endregion

    #region Edge Cases and Error Handling Tests

    [Fact]
    public void OldPhonePad_EmptyInputWithOnlySend_ReturnsEmptyString()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("#");

        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void OldPhonePad_NullInput_ThrowsArgumentNullException()
    {
        // Arrange, Act & Assert
        Assert.Throws<ArgumentNullException>(() => PhoneKeypadDecoder.OldPhonePad(null!));
    }

    [Fact]
    public void OldPhonePad_InputWithoutSend_ThrowsArgumentException()
    {
        // Arrange, Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => PhoneKeypadDecoder.OldPhonePad("222"));
        Assert.Contains("must end with '#'", exception.Message);
    }

    [Fact]
    public void OldPhonePad_EmptyString_ThrowsArgumentException()
    {
        // Arrange, Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => PhoneKeypadDecoder.OldPhonePad(""));
        Assert.Contains("must end with '#'", exception.Message);
    }

    [Fact]
    public void OldPhonePad_InvalidCharacter_ThrowsArgumentException()
    {
        // Arrange, Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => PhoneKeypadDecoder.OldPhonePad("22A#"));
        Assert.Contains("Invalid character", exception.Message);
    }

    #endregion

    #region Real-World Scenarios

    [Fact]
    public void OldPhonePad_Example3_HELLO_WorksCorrectly()
    {
        // This is the example from the problem statement
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("4433555 555666#");

        // Assert
        Assert.Equal("HELLO", result);
    }

    [Fact]
    public void OldPhonePad_Example4_Mystery_ReturnsCorrectOutput()
    {
        // Solving the mystery example: "8 88777444666*664#"
        // Let's break it down:
        // 8 = T
        // (space)
        // 88 = U
        // 777 = R
        // 444 = I
        // 666 = O (but then we have backspace)
        // * = backspace (removes O)
        // 664 = ??? Let's trace: 66 = N, 664 = continues from previous so 6664 total? No, 664 = N then 64
        // Actually: after backspace we have TURI, then 664 means:
        // 66 = N
        // (no space, so it continues? No, different key)
        // Wait, let me re-trace:
        // 8 = T, space, 88 = U, 777 = R, 444 = I, 666 = O, * removes O -> TURI
        // Then 664: 66 = N (from key 6), then 4 = G (from key 4)
        // Result: TURING

        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("8 88777444666*664#");

        // Assert
        Assert.Equal("TURING", result);
    }

    [Fact]
    public void OldPhonePad_TypingCAB_WorksCorrectly()
    {
        // From the problem description: "222 2 22" -> "CAB"
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("222 2 22#");

        // Assert
        Assert.Equal("CAB", result);
    }

    [Fact]
    public void OldPhonePad_CommonWord_HI_WorksCorrectly()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("44 444#");

        // Assert
        Assert.Equal("HI", result);
    }

    [Fact]
    public void OldPhonePad_CommonWord_YES_WorksCorrectly()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("999337777#");

        // Assert
        Assert.Equal("YES", result);
    }

    [Fact]
    public void OldPhonePad_CommonWord_NO_WorksCorrectly()
    {
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("66666#");

        // Assert
        Assert.Equal("NO", result);
    }

    [Fact]
    public void OldPhonePad_CorrectingTypo_WorksCorrectly()
    {
        // User types HI, makes mistake, corrects it
        // Arrange & Act
        string result = PhoneKeypadDecoder.OldPhonePad("44 4449*444#");

        // Assert
        Assert.Equal("HI", result);
    }

    #endregion

    #region Performance and Stress Tests

    [Fact]
    public void OldPhonePad_LongSequence_WorksCorrectly()
    {
        // Arrange
        string longInput = "222666333777#"; // COPS

        // Act
        string result = PhoneKeypadDecoder.OldPhonePad(longInput);

        // Assert
        Assert.Equal("COPS", result);
    }

    [Fact]
    public void OldPhonePad_VeryLongMessage_WorksCorrectly()
    {
        // Arrange - spell out "TESTING"
        // T=8, E=33, S=7777, T=8, I=444, N=66, G=4
        string input = "833377778444664#";

        // Act
        string result = PhoneKeypadDecoder.OldPhonePad(input);

        // Assert
        Assert.Equal("TESTING", result);
    }

    #endregion
}
