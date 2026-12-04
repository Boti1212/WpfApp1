using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    internal class HBEllenorzes
    {
        public static bool HBEmailellenorzes(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            if (email.Count(c => c == '@') != 1)
                return false;

            string[] reszek = email.Split('@');

            if (reszek[0].Length < 2)
                return false;

            if (reszek[0].Contains(' '))
                return false;

            if (reszek[1].Contains(' '))
                return false;

            string[] szolgaltatok =
            {
            "gmail", "freemail", "citromail",
            "outlook", "yahoo"
        };

            string[] vegzodesek =
            {
            "hu", "com", "net", "org", "edu.hu"
        };

            string[] domain = reszek[1].Split('.');

            if (domain.Length < 2)
                return false;

            if (!szolgaltatok.Contains(domain[0].ToLower()))
                return false;

            string vegzodes =
                string.Join(".", domain.Skip(1)).ToLower();

            return vegzodesek.Contains(vegzodes);
        }
    }
}
