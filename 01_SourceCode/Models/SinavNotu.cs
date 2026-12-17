using System;

namespace UniversityManagement.Models
{
    // Hesaplama kuralı formdan bağımsızdır. Rapor da aynı sonucu kullanabilir.
    public sealed class SinavNotu
    {
        public const decimal VizeAgirligi = 0.40m;
        // İki ağırlığın toplamı her zaman 1 olmalı.
        public const decimal FinalAgirligi = 1m - VizeAgirligi;

        // Dışarıdan set edilemediği için doğrulamayı atlayarak not değiştirilemez.
        public int Vize { get; }
        public int Final { get; }

        public SinavNotu(int vize, int final)
        {
            Dogrula(vize, "Vize");
            Dogrula(final, "Final");
            Vize = vize;
            Final = final;
        }

        // Puanı ayrıca saklamıyoruz. Böylece sınavlarla çelişen bir değer oluşmaz.
        public decimal BasariPuani => Vize * VizeAgirligi + Final * FinalAgirligi;

        private static void Dogrula(int not, string alan)
        {
            // 0 ve 100 geçerli sınır değerleridir.
            if (not < 0 || not > 100)
                throw new ArgumentOutOfRangeException(alan, alan + " 0 ile 100 arasında olmalıdır.");
        }
    }
}
