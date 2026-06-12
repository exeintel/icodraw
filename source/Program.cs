namespace icodraw;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== icodraw by ExEintel ===");
            Console.WriteLine("Icon Drawing Program");
            Console.WriteLine();
            Console.WriteLine("0 - Exit");
            Console.WriteLine("1 - 16x16 Pixel Editor");
            Console.WriteLine("2 - 32x32 Pixel Editor");
            Console.WriteLine("3 - 64x64 Pixel Editor");
            Console.WriteLine("4 - Full Paint");
            Console.WriteLine();
            Console.Write("Select: ");

            string input = Console.ReadLine()?.Trim() ?? "";

            if (input == "0")
                return;

            Form? form = input switch
            {
                "1" => new PixelEditorForm(16),
                "2" => new PixelEditorForm(32),
                "3" => new PixelEditorForm(64),
                "4" => new PaintForm(),
                _ => null
            };

            if (form != null)
            {
                form.ShowDialog();
                form.Dispose();
            }
            else
            {
                Console.WriteLine("Invalid option. Press any key...");
                Console.ReadKey();
            }
        }
    }
}
