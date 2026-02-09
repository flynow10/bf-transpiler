namespace brainfuck_transpiler.Utils;

public static class FileUtils
{
    public static string LoadFile(string filePath)
    {
        String fileText;

        try
        {
            StreamReader sr = new StreamReader(filePath);

            fileText = sr.ReadToEnd();
        }
        catch (Exception e)
        {
            Console.WriteLine("Failed to read file " + filePath);
            Console.WriteLine(e.Message);
            return string.Empty;
        }

        return fileText;
    }

    public static void SaveFile(string filePath, string text)
    {
        try
        {
            File.WriteAllText(filePath, text);
        }
        catch (Exception e)
        {
            Console.WriteLine("Failed to write file " + filePath);
            Console.WriteLine(e.Message);
        }
    }
}