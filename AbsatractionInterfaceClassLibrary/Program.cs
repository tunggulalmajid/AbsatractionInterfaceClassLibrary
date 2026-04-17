using AbsatractionInterfaceClassLibrary;

internal class Program
{
    private static void Main(string[] args)
    {
        //tidak modular
        //TransferBank transfer1 = new TransferBank();
        //transfer1.MetodePembayaran(10000);
        //transfer1.TampilkanMetode();
        //transfer1.info();
        //EWallet wallet = new EWallet();
        //wallet.MetodePembayaran(100000);
        //wallet.TampilkanMetode();

        //transfer1.createTransaksi();

        //Modular
        TransferBank transfer1 = new TransferBank();
        transfer1.MetodePembayaran(10000);
        EWallet wallet = new EWallet();
        wallet.MetodePembayaran(1000);


        
    }
}