using App.IO;
using System.Runtime.CompilerServices;
using TextReader = App.IO.TextReader;

namespace App;

internal sealed class Program
{
    public static Type str = typeof(string);
    public static Type number = typeof(int);
    public static Type date = typeof(DateTime);
    public static Type guid = typeof(Guid);

    static void Main(string[] args)
    {
        string path = Path.Combine(
            AppContext.BaseDirectory,
            "../../..",
            "Data", "demo1.txt"
        );

        CsvReader.SetSeperator(';');
        CsvWriter.SetSeperator(';');

        var dic = TextReader.ReadAndCount(path);
        foreach (var i in dic.Keys)
        {
            Console.WriteLine($"Key: {i} - Value: {dic[i]}");
        }

        //CsvWriter.Write(path, new List<object[]>
        //                        {
        //                            new object[] { "Hello", 1, 2, 3, DateTime.Today, Guid.NewGuid() },
        //                            new object[] { "World", 4, 5, 6, DateTime.Now, Guid.NewGuid() }
        //                        });
        //List<object[]> help = CsvReader.Read(path, str, number, number, number, date, guid);

        //for (int i = 0; i < help.Count; i++)
        //{
        //    for (int j = 0; j < help[i].Count(); j++)
        //    {
        //        Type type = help[i][j].GetType();
        //        Console.WriteLine($"{help[i][j]} type: {type}");
        //    }
        //}
    }
}
