using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections;

// to find BRA BRA BRA

public class Accumul 
{
	public   string Accum(string s) 
  {
        if (string.IsNullOrEmpty(s))
        {
            return string.Empty;
        }

        List<string> final = new List<string>();
        for(int i = 0; i < s.Length; i++)
        {
            char originalChar = s[i];
            int count = i + 1;

            string reapedLower = new string(char.ToLower(originalChar), count);

            string finalSeg = char.ToUpper(originalChar) + reapedLower.Substring(1);

            final.Add(finalSeg);
        }

        return string.Join("-", final);
  }
}