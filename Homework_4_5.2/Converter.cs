namespace ConsoleAppProject
{
    public class Converter
    {
        // Курс долара
        private readonly decimal usdRate;
        // Курс євро
        private readonly decimal eurRate;

        // Конструктор класу
        public Converter(decimal usd, decimal eur)
        {
            usdRate = usd;
            eurRate = eur;
        }

        // UAH в USD
        public decimal ConvertUahToUsd(decimal uahAmount)
        {
            return uahAmount / usdRate;
        }

        // UAH в EUR
        public decimal ConvertUahToEur(decimal uahAmount)
        {
            return uahAmount / eurRate;
        }

        // USD в UAH
        public decimal ConvertUsdToUah(decimal usdAmount)
        {
            return usdAmount * usdRate;
        }

        // EUR в UAH
        public decimal ConvertEurToUah(decimal eurAmount)
        {
            return eurAmount * eurRate;
        }

        // USD в EUR
        public decimal ConvertUsdToEur(decimal usdAmount)
        {
            // Логіка: (USD -> UAH) -> EUR
            decimal uah = ConvertUsdToUah(usdAmount);
            return ConvertUahToEur(uah);
        }

        // EUR в USD
        public decimal ConvertEurToUsd(decimal eurAmount)
        {
            // Логіка: (EUR -> UAH) -> USD
            decimal uah = ConvertEurToUah(eurAmount);
            return ConvertUahToUsd(uah);
        }
    }
}