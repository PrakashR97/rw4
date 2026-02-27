private static void EditFile(string inputPath, string outputPath)
{
    using (var reader = new StreamReader(inputPath))
    using (var writer = new StreamWriter(outputPath))
    {
        string line;
        int blockLevel = 0;

        while ((line = reader.ReadLine()) != null)
        {
            string trimmed = line.Trim();

            // Start block on DECLARE or BEGIN
            if (Regex.IsMatch(trimmed, @"^\s*(declare|begin)\b", RegexOptions.IgnoreCase))
            {
                blockLevel++;
                writer.WriteLine(line);
                Console.WriteLine(line);
                continue;
            }

            // End block on END
            if (Regex.IsMatch(trimmed, @"^\s*end\b", RegexOptions.IgnoreCase))
            {
                writer.WriteLine(line);
                Console.WriteLine(line);

                if (blockLevel > 0)
                    blockLevel--;

                continue;
            }

            // Outside PL/SQL block
            if (blockLevel == 0)
            {
                if (trimmed == "/")
                {
                    writer.WriteLine("GO");
                    Console.WriteLine("GO");
                    continue;
                }

                if (trimmed.EndsWith(";"))
                {
                    writer.WriteLine(line.TrimEnd().TrimEnd(';'));
                    writer.WriteLine("GO");

                    Console.WriteLine(line.TrimEnd().TrimEnd(';'));
                    Console.WriteLine("GO");
                    continue;
                }
            }

            writer.WriteLine(line);
            Console.WriteLine(line);
        }
    }
}
