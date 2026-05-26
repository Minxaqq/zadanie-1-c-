class BankKonto
{
    private String wlasciciel;
     private double saldo;

     public BankKonto(String wlasciciel, double saldo)
     {
         this.wlasciciel = wlasciciel;
         this.saldo = saldo;
     }

     public void wplata(double kwota)
     {
         saldo = saldo + kwota;
     }

     public void wyplata(double kwota)
     {
         if (saldo > kwota)
         {
             saldo = saldo -  kwota;
         }
         else
         {
             Console.WriteLine("saldo jest niewystarczajace");
         }
        
     }

     public void wyswietlSaldo()
     {
         Console.WriteLine("Saldo: " + saldo);
     }
     
}
class Program
{
    static void Main(string[] args)
    {
        BankKonto konto1 = new BankKonto("jacek ", 1345);
        konto1.wplata(500);
        konto1.wyplata(100);
        konto1.wyswietlSaldo();
        
    }
}