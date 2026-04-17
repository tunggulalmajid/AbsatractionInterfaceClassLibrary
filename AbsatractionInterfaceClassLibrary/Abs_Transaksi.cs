using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsatractionInterfaceClassLibrary
{
    public abstract class Transaksi
    {
        public string id { get; set; }
        public abstract void SimpanTransaksi();
    }

}
