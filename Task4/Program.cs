using itstep_hw_28_11.Morse;

string morseText = Console.ReadLine();

string normalText = Decode.DecodeText(morseText);

Console.WriteLine(morseText);
Console.WriteLine(normalText);