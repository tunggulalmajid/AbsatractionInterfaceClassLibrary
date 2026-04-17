using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsatractionInterfaceClassLibrary
{
    public class EWallet : Pembayaran
    {
        public EWallet() : base("E-Wallet") { }

        public override void MetodePembayaran(decimal jumlah)
        {
            Console.WriteLine($"Membayar {jumlah} menggunakan E-Wallet.");
            Console.WriteLine("Scan QR Code...");
            Console.WriteLine("Saldo terpotong!");
        }
    }
}
