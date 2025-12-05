using System.Text;

namespace itstep_hw_28_11.Morse;

public class Encode
{
    public static readonly Dictionary<char, string> EncodeTable = new()
    {
        ['A'] = ".-",
        ['B'] = "-...",
        ['C'] = "-.-.",
        ['D'] = "-..",
        ['E'] = ".",
        ['F'] = "..-.",
        ['G'] = "--.",
        ['H'] = "....",
        ['I'] = "..",
        ['J'] = ".---",
        ['K'] = "-.-",
        ['L'] = ".-..",
        ['M'] = "--",
        ['N'] = "-.",
        ['O'] = "---",
        ['P'] = ".--.",
        ['Q'] = "--.-",
        ['R'] = ".-.",
        ['S'] = "...",
        ['T'] = "-",
        ['U'] = "..-",
        ['V'] = "...-",
        ['W'] = ".--",
        ['X'] = "-..-",
        ['Y'] = "-.--",
        ['Z'] = "--..",

        ['0'] = "-----",
        ['1'] = ".----",
        ['2'] = "..---",
        ['3'] = "...--",
        ['4'] = "....-",
        ['5'] = ".....",
        ['6'] = "-....",
        ['7'] = "--...",
        ['8'] = "---..",
        ['9'] = "----.",

        [' '] = "/",
        ['.'] = ".-.-.-",
        [','] = "--..--",
        ['?'] = "..--..",
        ['!'] = "-.-.--",
        ['/'] = "-..-.",
        ['+'] = ".-.-.",
        ['-'] = "-....-",
        ['='] = "-...-"
    };
    
    public static string EncodeText(string text)
    {
        
        var resultText = new StringBuilder();

        foreach (char c in text)
        {
            resultText.Append(EncodeTable[char.ToUpper(c)] + ' ');
        }
        
        return resultText.ToString();
    }
    
}