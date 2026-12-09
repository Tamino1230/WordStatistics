using System;
using System.Collections.Generic;
using System.Text;

namespace App.IO;

// Test Files:
// smallest: https://zewasat.sharepoint.com/:t:/r/sites/GrundausbildungITApplikationsentwicklerinfrLehrlinge2026-Projekt4/Freigegebene%20Dokumente/P3-Wortstatistik/data/demo1.txt?d=wa364e1bc0fc04d9b994b4c4b52d42b73&csf=1&web=1&e=frqfdU
// middle:   https://zewasat.sharepoint.com/:t:/r/sites/GrundausbildungITApplikationsentwicklerinfrLehrlinge2026-Projekt4/Freigegebene%20Dokumente/P3-Wortstatistik/data/demo2.txt?d=w1ad813f3f73f441ea25eb9df766fa3ea&csf=1&web=1&e=Y32tcW
// 33mb:     https://zewasat.sharepoint.com/:t:/r/sites/GrundausbildungITApplikationsentwicklerinfrLehrlinge2026-Projekt4/Freigegebene%20Dokumente/P3-Wortstatistik/data/demo3.txt?d=w65a58a5936aa425ea744ae36f966d92e&csf=1&web=1&e=
public static class TextReader
{
    public static string Normalize(string input)
    {
        return input.Trim().ToLower().Replace(".", "").Replace(",", "");
    }

    public static Dictionary<string, int> ReadAndCount(string path)
    {
        Dictionary<string, int> words = new();

        using (StreamReader sr = new(path))
        {
            while (!sr.EndOfStream)
            {
                string line = sr.ReadLine()!;
                string[] split = line.Split(" ");

                for (int i = 0; i < split.Length; i++)
                {
                    string word = Normalize(split[i]); // to lower
                                                   // or not to lower?
                    if (words.TryGetValue(word, out int temp))
                        words[word] = temp + 1;
                    else
                        words[word] = 1;
                }
            }
        }

        return words;
    }
}
