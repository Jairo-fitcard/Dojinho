using Dojinho.Domain.BaseCliente;
using Dojinho.Domain.FitcarAutorizador;

namespace Dojinho.Domain
{
    public class ContextoValidacao
    {
        public Condutor Condutor { get; init; }
        public string Senha { get; init; }
        public string? DescricaoEntrada { get; init; }
        public string? PermissaoMenuRestricao { get; init; }
        public string? BancoCliente { get; init; }
        public Requisicao? Requisicao { get; init; }
    }
}
