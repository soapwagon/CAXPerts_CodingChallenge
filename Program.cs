using CAXPerts_CodingChallenge.Modules;

// call the number parser with the txt file
NumberParser numberParser = new NumberParser();
await numberParser.ParseNumberFile("NumberParserExtended.txt");