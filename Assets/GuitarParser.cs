using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GuitarParser : MonoBehaviour
{
    [SerializeField] TextAsset TextAsset;
    [SerializeField] TextAsset Table;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /*
         *  e|------------|----------|-------------|
            B|------------|----------|-------------|
            G|------------|-6----5---|-6----5------|
            D|--------6---|-6----3---|-6-8--3------|
            A|-6-6--8---6-|----------|---------6-8-|
            E|------------|-6----4---|-6----4------|

            e|------------|----------|
            B|------------|----------|
            G|-6----5-----|-6--------|
            D|-6----3-----|-6-8------|
            A|------------|----------|
            E|-6----4-----|-6--------| 
         /**/

        var tableFiles = Table.text.Split("\r\n");
        var table = new List<string[]>();
        foreach ( var tableFile in tableFiles)
        {
            table.Add(tableFile.Split(" "));
        }

        var text = TextAsset.text;

        var files = text.Split("\r\n");
        List<string> usefulFiles = new();
        List<string> guitarStrings = new();

        foreach(var file in files)
        {
            if (!string.IsNullOrEmpty(file))
            {
                usefulFiles.Add(file);
            }
        }


        //UNIFY FILES IN THE 6 CORDS
        if(usefulFiles.Count > 6)
        {
            for(int i = 0; i < 6; i++)
            {
                var file = "";
                for(int j = 0; j*6 < usefulFiles.Count; j++)
                {
                    var aux = ParseFile(usefulFiles[j*6 + i]);
                    file += aux;
                }
                Debug.Log(file);
                guitarStrings.Add(file);
            }
        }

        ParseNumbers(guitarStrings);

        List<string[]> cuerdas = new();
        int compCount = 0;


        foreach(var file in guitarStrings)
        {
            var nfile = file.Substring(1, file.Length - 1).Split("|");
            cuerdas.Add(nfile);
            compCount = nfile.Length;
        }

        List<string> columns = new();

        for (int j = 0; j < compCount; j++) 
        {
            var compL = cuerdas[0][j].Length;
            for (int t = 0; t < compL; t++)
            {
                var col = "";
                for (int i = 0; i < cuerdas.Count; i++)
                {
                    var cuerda = cuerdas[i];

                    col += cuerda[j][t];


                }
                //Debug.Log(col);
                columns.Add(col);
            }
            columns.Add("|");
        }

        string allText = "";
        foreach (var col in columns)
        {
            if (col != "|")
            {
                string nota = GetNota(col, table);
                if(!string.IsNullOrEmpty(nota))
                    allText += nota + "\n";
            }
            else
            {
                allText += "|\n";
            }
        }

        Debug.Log(allText);


    }

    private void ParseNumbers(List<string> guitarStrings)
    {
        for(int i=0; i< guitarStrings.Count; i++) 
        {
            var gString = guitarStrings[i];
            CleanNumber(guitarStrings, gString, i, "10", "A");
            CleanNumber(guitarStrings, gString, i, "11", "B");
            CleanNumber(guitarStrings, gString, i, "12", "C");
        }
    }

    void CleanNumber(List<string> guitarStrings, string gString, int idx, string number, string replace)
    {
        while (gString.Contains(number))
        {
            //var index = gString.IndexOf(number, StringComparison.OrdinalIgnoreCase);
            gString = gString.Replace(number, replace);
            guitarStrings[idx] = gString;
        }
    }
    
    string GetNota(string guitarCol, List<string[]> table)
    {
        string toRet = "";
        int tableLength = table[0].Length;
        for (int i = 0; i < guitarCol.Length; i++)
        {
            //e, B, G, D, A, E
            var g = guitarCol[i];
            if (g != '-')
            {
                var idx = (GetIndexFromHex(g) - 1);
                if (idx < 0)
                    idx += tableLength;
                toRet += table[i][idx] + " ";
            }
        }
        return toRet;
    }/**/

    int GetIndexFromHex(char c)
    {
        if (c >= '0' || c <= '9')
        {
            return c - '0';
        }
        else 
        {
            return c + 10 - 'A';
        }

    }

    string ParseFile(string file)
    {
        var toRet = file.ToLower().Replace("e", "").Replace("b", "").Replace("g", "").Replace("d", "").Replace("a", "");
        return toRet.Substring(0, toRet.Length - 1);
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
