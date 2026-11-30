namespace Nager.Country.Currencies
{
    /// <summary>
    /// Ars Currency
    /// </summary>
    public sealed class ArsCurrency : ICurrency
    {
        /// <inheritdoc/>
        public string? Symbol => "$";

        /// <inheritdoc/>
        public string? Singular => "dollar";

        /// <inheritdoc/>
        public string? Plural => "dollars";

        /// <inheritdoc/>
        public string IsoCode => "ARS";

        /// <inheritdoc/>
        public string NumericCode => "032";

        /// <inheritdoc/>
        public string Name => "Argentine peso";

        /// <inheritdoc/>
        public int DecimalDigits => 2;
    }
}
