namespace Deflator.Domain.Interfaces
{
    public interface IRuleResolver
    {
        decimal? Resolver(
            string loja,
            byte modelo,
            string? categoria);
    }
}
