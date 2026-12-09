using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace T1.Services
{
    internal class DatatypeService
    {
        public void startDatatype()
        {
            var a = 4.987654321987654321;
            var b = 3.14159265358f;
            var c = 3.5m;
            var d = 0xFeeL;
            var e = 347u;
            var f = 314159E-5F;
            var g = "B\bEngel\'";
            var h = '\a';

            printVariable(a, nameof(a));
            printVariable(b, nameof(b));
            printVariable(c, nameof(c));
            printVariable(d, nameof(d));
            printVariable(e, nameof(e));
            printVariable(f, nameof(f));
            printVariable(g, nameof(g));
            printVariable(h, nameof(h));

            var ba = 3 != 3 && 4 <= 7;
            var bb = 87 / 4 + 21f;
            var bc = "Hallo Welt!"[6];
            var bd = "coder" + 4 + "ever";
            //var be = 987654 * 12345;
            var bf = 424 + "You";
            var bg = 4.0 * 37 % 7;
            var bh = 1 != 0 ? 3.0f : 2.7;

            printVariable(ba, nameof(ba));
            printVariable(bb, nameof(bb));
            printVariable(bc, nameof(bc));
            printVariable(bd, nameof(bd));
            //printVariable(be, nameof(be));
            printVariable(bf, nameof(bf));
            printVariable(bg, nameof(bg));
            printVariable(bh, nameof(bh));

        }

        private void printVariable(Object o, String c)
        {
            Console.WriteLine();
            Console.WriteLine("--- Variable " + c + " ---");
            Console.WriteLine("Datentyp: " + o.GetType());
            Console.WriteLine("Ergebnis: " + o);
        }
    }
}
