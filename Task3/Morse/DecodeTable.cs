using System.Text;

namespace itstep_hw_28_11.Morse;

public class Decode
{
    public static readonly Dictionary<string, char> DecodeTable = new()
    {
        [".-"] = 'A',
        ["-..."] = 'B',
        ["-.-."] = 'C',
        ["-.."] = 'D',
        ["."] = 'E',
        ["..-."] = 'F',
        ["--."] = 'G',
        ["...."] = 'H',
        [".."] = 'I',
        [".---"] = 'J',
        ["-.-"] = 'K',
        [".-.."] = 'L',
        ["--"] = 'M',
        ["-."] = 'N',
        ["---"] = 'O',
        [".--."] = 'P',
        ["--.-"] = 'Q',
        [".-."] = 'R',
        ["..."] = 'S',
        ["-"] = 'T',
        ["..-"] = 'U',
        ["...-"] = 'V',
        [".--"] = 'W',
        ["-..-"] = 'X',
        ["-.--"] = 'Y',
        ["--.."] = 'Z',

        ["-----"] = '0',
        [".----"] = '1',
        ["..---"] = '2',
        ["...--"] = '3',
        ["....-"] = '4',
        ["....."] = '5',
        ["-...."] = '6',
        ["--..."] = '7',
        ["---.."] = '8',
        ["----."] = '9',
    
        ["/"] = ' ',
        [".-.-.-"] = '.',
        ["--..--"] = ',',
        ["..--.."] = '?',
        ["-.-.--"] = '!',
        ["-..-."] = '/',
        [".-.-."] = '+',
        ["-....-"] = '-',
        ["-...-"] = '='
    };

    public static string DecodeText(string text)
    {
        var resultText = new StringBuilder();
        string[] letterCodes = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string letterCode in letterCodes)
        {
            resultText.Append(DecodeTable[letterCode]);
        }
        
        return resultText.ToString();
    }
}