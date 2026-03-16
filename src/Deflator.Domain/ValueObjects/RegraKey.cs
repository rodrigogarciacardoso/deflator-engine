namespace Deflator.Domain.ValueObjects
{
    public readonly struct RegraKey
    {
        public readonly string Loja;
        public readonly byte Modelo;
        public readonly string? Categoria;

        public RegraKey(string loja, byte modelo, string? categoria)
        {
            Loja = loja;
            Modelo = modelo;
            Categoria = categoria;
        }
    }
}
