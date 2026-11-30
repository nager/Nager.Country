namespace Nager.Country.Currencies
{
    /// <summary>
    /// Ttd Currency
    /// </summary>
    public sealed class TtdCurrency : ICurrency
    {
        /// <inheritdoc/>
        public string? Symbol => "$";

        /// <inheritdoc/>
        public string? Singular => null;

        /// <inheritdoc/>
        public string? Plural => null;

        /// <inheritdoc/>
        public string IsoCode => "TTD";

        /// <inheritdoc/>
        public string NumericCode => "780";

        /// <inheritdoc/>
        public string Name => "Trinidad and Tobago Dollar";

        /// <inheritdoc/>
        public int DecimalDigits => 2;
    }
}
