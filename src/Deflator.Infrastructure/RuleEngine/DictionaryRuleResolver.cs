using Deflator.Domain.Entities;
using Deflator.Domain.Interfaces;

public class DictionaryRuleResolver : IRuleResolver
{
    private volatile Dictionary<string, decimal> _snapshot = new();

    public void AtualizarSnapshot(IEnumerable<RegraDeflacao> regras)
    {
        var dict = new Dictionary<string, decimal>();

        foreach (var r in regras)
        {
            var key = BuildKey(
                r.SiglaLoja,
                r.ModeloReceita,
                r.CategoriaVeiculo);

            dict[key] = r.PercentualDeflacao;
        }

        _snapshot = dict;
    }

    public decimal? Resolver(string loja, byte modelo, string? categoria)
    {
        var rules = _snapshot;

        var key = BuildKey(loja, modelo, categoria);

        if (rules.TryGetValue(key, out var value))
            return value;

        key = BuildKey(loja, modelo, null);

        if (rules.TryGetValue(key, out value))
            return value;

        return null;
    }

    private static string BuildKey(string loja, byte modelo, string? categoria)
    {
        return string.Concat(loja, "|", modelo, "|", categoria);
    }
}