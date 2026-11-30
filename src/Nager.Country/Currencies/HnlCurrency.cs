namespace Nager.Country.Currencies
{
    /// <summary>
    /// Hnl Currency
    /// </summary>
    public sealed class HnlCurrency : ICurrency
    {
        /// <inheritdoc/>
        public string? Symbol => "L";

        /// <inheritdoc/>
        public string? Singular => null;

        /// <inheritdoc/>
        public string? Plural => null;

        /// <inheritdoc/>
        public string IsoCode => "HNL";

        /// <inheritdoc/>
        public string NumericCode => "340";

        /// <inheritdoc/>
        public string Name => "Honduran Lempira";

        /// <inheritdoc/>
        public int DecimalDigits => 2;
    }
}
