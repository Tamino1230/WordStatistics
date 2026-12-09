using System;
using System.Collections.Generic;
using System.Text;

namespace App.Entities;

public class FileReport
{
    private Dictionary<string, int> _words
    {
        get;
        init;
    }

    public FileReport(Dictionary<string, int> words)
    {
        _words = words;
    }


}
