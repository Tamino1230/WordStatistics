using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace App.IO;

public static class CsvReader
{
    private static char _seperator = ',';

    public static void SetSeperator(char sep)
    {
        _seperator = sep;
    }

    public static List<object[]> Read(string path, params Type[] types)
    {
        List<object[]> lines = new();

        using (StreamReader sr = new(path))
        {
            while (!sr.EndOfStream)
            {
                string line = sr.ReadLine()!;
                string[] elements = line.Split(_seperator);

                object[] items = new object[elements.Length];

                for (int i = 0; i < elements.Length; i++)
                {
                    if (types[i] == typeof(Guid))
                        items[i] = Guid.Parse(elements[i]);
                    else
                        items[i] = Convert.ChangeType(elements[i], types[i]);
                }

                lines.Add(items);
            }
        }

        return lines;
    }
}
