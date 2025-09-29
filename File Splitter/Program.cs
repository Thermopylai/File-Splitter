namespace File_Splitter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Usage: FileSplitter <file_name> <part_size_in_kB>");
            }
            else
            {
                int size;
                if (!File.Exists(args[0]))
                {
                    Console.WriteLine($"File {args[0]} not found.");
                }
                else if (!int.TryParse(args[1], out size) || size <= 0)
                {
                    Console.WriteLine("Part size must be a positive integer.");
                }
                else
                {
                    int SIZE = size * 1024;
                    byte[] buffer = new byte[SIZE];
                    using (FileStream fs = new FileStream(args[0], FileMode.Open, FileAccess.Read))
                    {
                        int index = 0;
                        int bytesRead;
                        int dot = args[0].LastIndexOf('.');
                        string ext = args[0].Substring(dot + 1);
                        string name = args[0].Substring(0, dot);

                        while ((bytesRead = fs.Read(buffer, 0, SIZE)) > 0)
                        {
                            string fileName = $"{name}-{index.ToString("000")}.{ext}";
                            using (FileStream chunkStream = new FileStream(fileName, FileMode.Create, FileAccess.Write))
                            {
                                chunkStream.Write(buffer, 0, bytesRead);
                                Console.WriteLine($"File {fileName} created in {Directory.GetCurrentDirectory()}.");
                            }
                            index++;
                        }
                        Console.WriteLine($"File {args[0]} split in {index} parts of {SIZE} bytes.");
                    }
                }
            }
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
