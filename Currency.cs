namespace CurrencyConverterApplication
{
    public class Currency
    {
        public string الرمز { get; private set; }
        public string العملة { get; private set; }
        public decimal السعر { get; private set; }

        public Currency(string code, string name, decimal rate)
        {
            الرمز = code;
            العملة = name;
            السعر = rate;
        }

        public decimal ConvertTo(decimal amount, Currency target)
        {
            decimal scaledAmount = amount * target.السعر;
            return scaledAmount / السعر;
        }
    }

    public class CurrencyPair
    {
        public string من { get; private set; }
        public string إلى { get; private set; }

        public CurrencyPair(Currency fromCurrency, Currency toCurrency)
        {
            من = fromCurrency.الرمز;
            إلى = toCurrency.الرمز;
        }
    }
}
