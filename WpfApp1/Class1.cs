using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    internal class Class1
    {
        public int sportolo_id { get; set; }
        public string nev { get; set; }
        public string email { get; set; }
        public string szuletesi_datum { get; set; }

        public override string ToString()
        {
            return nev;
        }
    }

    public class BLEddzes
    {
        public int edzes_id { get; set; }
        public string edzes_datum { get; set; }
        public int idotartam { get; set; }
        public int kaloria { get; set; }
        public int sportolo_id { get; set; }
        public string nev { get; set; }
    }
}
