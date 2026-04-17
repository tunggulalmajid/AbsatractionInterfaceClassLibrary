using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsatractionInterfaceClassLibrary
{
    public abstract class Pembayaran
    {
        public string Namametode { get; set; }

        public Pembayaran(string Namametode)
        {
            this.Namametode = Namametode;
        }

        public abstract void MetodePembayaran(decimal jumlah);
        public void TampilkanMetode()
        {
            Console.WriteLine($"metode pembayaran menggunakan {Namametode}");
        }
    }

}
