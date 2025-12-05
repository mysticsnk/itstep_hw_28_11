using itstep_hw_28_11.Morse;

string normalText = Console.ReadLine();

string morseText = Encode.EncodeText(normalText);

Console.WriteLine(morseText);