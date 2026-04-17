using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsatractionInterfaceClassLibrary
{
    public class TransferBank : Pembayaran, IUpdate, ICreate
    {
        public TransferBank() : base("Transfer Bank") { }
        public override void MetodePembayaran(decimal jumlah)
        {
            Console.WriteLine($"Pembayaran dilakukan sebanyak Rp.{jumlah}");
        }
        public void info()
        {
            Console.WriteLine("Test ajah");
        }

        public void createTransaksi()
        {
            Console.WriteLine("Hai aku transaksi");
        }

        public void updateTransaksi()
        {
            Console.WriteLine("transaksi Terupdate");
        }
    }
}
