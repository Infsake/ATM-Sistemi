double bakiye = 1000;
int secim = 0;

Console.WriteLine("ATM Makinesine Hoşgeldiniz!");
while (secim != 4)
{
    Console.WriteLine("Bakiye Sorgula: 1");
    Console.WriteLine("Para Yatırma: 2");
    Console.WriteLine("Para Çekme: 3");
    Console.WriteLine("Çıkış: 4");
    Console.Write("Lütfen bir seçenek giriniz: ");
    secim = Convert.ToInt32(Console.ReadLine());

    switch (secim)
    {
        case 1:
            Console.WriteLine($"Bakiyeniz: {bakiye} TL");
            break;
        case 2:
            Console.Write("Yatırmak istediğiniz tutarı giriniz: ");
            bakiye += Convert.ToDouble(Console.ReadLine());
            break;
        case 3:
            Console.Write("Çekmek istediğiniz tutarı giriniz: ");
            double cekilecekTutar = Convert.ToDouble(Console.ReadLine());
            if (cekilecekTutar > bakiye)
            {
                Console.WriteLine("Yetersiz bakiye!");
            }
            else
            {
                bakiye -= cekilecekTutar;
            }
            break;
        case 4:
            Console.WriteLine("Çıkış yapılıyor...");
            break;
        default:
            Console.WriteLine("Geçersiz seçenek! Lütfen tekrar deneyiniz.");
            break;
    }
}