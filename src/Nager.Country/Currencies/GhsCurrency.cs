namespace Nager.Country.Currencies
{
    /// <summary>
    /// Ghs Currency
    /// </summary>
    public sealed class GhsCurrency : ICurrency
    {
        /// <inheritdoc/>
        public string? Symbol => "GH₵";

        /// <inheritdoc/>
        public string? Singular => null;

        /// <inheritdoc/>
        public string? Plural => null;

        /// <inheritdoc/>
        public string IsoCode => "GHS";

        /// <inheritdoc/>
        public string NumericCode => "936";

        /// <inheritdoc/>
        public string Name => "Ghanaian cedi";

        /// <inheritdoc/>
        public int DecimalDigits => 2;
    }
}
