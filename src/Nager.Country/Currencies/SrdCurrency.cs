namespace Nager.Country.Currencies
{
    /// <summary>
    /// Srd Currency
    /// </summary>
    public sealed class SrdCurrency : ICurrency
    {
        /// <inheritdoc/>
        public string? Symbol => "$";

        /// <inheritdoc/>
        public string? Singular => null;

        /// <inheritdoc/>
        public string? Plural => null;

        /// <inheritdoc/>
        public string IsoCode => "SRD";

        /// <inheritdoc/>
        public string NumericCode => "968";

        /// <inheritdoc/>
        public string Name => "Surinamese dollar";

        /// <inheritdoc/>
        public int DecimalDigits => 2;
    }
}
