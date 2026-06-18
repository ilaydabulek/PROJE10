namespace PROJE10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //GİRİLEN METNİN HER BİR KELİMESİNİN BAŞ HARFİNİ ALARAK ARAYA NOKTA KOYUP KISALTMASINI EKRANA YAZAN KOD
            try
            {
                Console.Write("Metni Giriniz : ");
                string Metin = Console.ReadLine();
                string[] kelimeDizisi = Metin.Split(' ');
                string kisaltma = " ";
                foreach (string kelime in kelimeDizisi)
                {
                    kisaltma += kelime[0].ToString() + ".";
                }
                Console.WriteLine(kisaltma.ToUpper());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Console.ReadKey();
            }
        }
    }
}
