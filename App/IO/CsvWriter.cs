using System;
using System.Collections.Generic;
using System.Text;

namespace App.IO;

public static class CsvWriter
{
    private static char _seperator = ',';
    public static void SetSeperator(char sep)
    {
        _seperator = sep;
    }

    public static void Write(string path, List<object[]> lines)
    {
        using StreamWriter sw = new(path);

        foreach (object[] line in lines)
        {
            sw.WriteLine(string.Join(_seperator, line));
        }
    }
}
