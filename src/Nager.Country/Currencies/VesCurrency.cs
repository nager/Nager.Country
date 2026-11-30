namespace Nager.Country.Currencies
{
    /// <summary>
    /// Ves Currency
    /// </summary>
    public sealed class VesCurrency : ICurrency
    {
        /// <inheritdoc/>
        public string? Symbol => "Bs.S";

        /// <inheritdoc/>
        public string? Singular => null;

        /// <inheritdoc/>
        public string? Plural => null;

        /// <inheritdoc/>
        public string IsoCode => "VES";

        /// <inheritdoc/>
        public string NumericCode => "928";

        /// <inheritdoc/>
        public string Name => "Venezuelan Bolívar";

        /// <inheritdoc/>
        public int DecimalDigits => 2;
    }
}
