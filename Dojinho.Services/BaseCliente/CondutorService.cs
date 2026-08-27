using Dojinho.Data.Interfaces.BaseCliente;
using Dojinho.Domain;
using Dojinho.Domain.BaseCliente;
using Dojinho.Domain.FitcarAutorizador;
using Dojinho.Domain.Helpers;
using Dojinho.Domain.Icode;
using Dojinho.Services.Interfaces.BaseCliente;
using Dojinho.Services.Interfaces.Icode;

namespace Dojinho.Services.BaseCliente
{
    public class CondutorService
    {
        private readonly ICondutorRepository _condutorRepository;
        private readonly IPermissaoXClienteService _permissaoXClienteService;
        private readonly IVeiculoService _veiculoService;
        private PermissaoXCliente _permissaoMenuRestricao;
        private string _bancoCliente;
        public CondutorService(ICondutorRepository condutorRepository,
                               IPermissaoXClienteService permissaoXClienteService,
                               IVeiculoService veiculoService,
                               string bancoCliente)
        {
            _condutorRepository = condutorRepository;
            _permissaoXClienteService = permissaoXClienteService;
            _veiculoService = veiculoService;
            _bancoCliente = bancoCliente;
        }

        public ERetorno ValidarCondutor(Condutor condutor, string senha, int codigoCliente, Veiculo veiculo, Requisicao requisicao)
        {
            CarregarPermissoes(codigoCliente);

            (bool controleFluxo, ERetorno retorno) = ValidacoesCondutor(condutor, veiculo, requisicao);
            if (!controleFluxo)
                return retorno;
            (controleFluxo, retorno) = ValidarSenhaCondutor(condutor, senha, requisicao.DescricaoEntrada);
            if (!controleFluxo)
                return retorno;
            CadastrarSenha(condutor, senha);

            AtualizarFlagVeiculo(veiculo);
            return ERetorno.EmProcesso;
        }

        private void AtualizarFlagVeiculo(Veiculo veiculo)
        {
            _veiculoService.AtualizarFlagLiberaVeiculo(veiculo, _bancoCliente);
        }

        private void CadastrarSenha(Condutor condutor, string senha)
        {
            if (SenhaHelper.VerificarSenhaAntigaVaziaParaCadastrarNovaSenha(condutor.Senha, senha))
                _condutorRepository.CadastrarSenha(condutor, senha, _bancoCliente);
        }

        private void CarregarPermissoes(int codigoCliente)
        {
            _permissaoMenuRestricao = _permissaoXClienteService.ObterPermissao(codigoCliente, Permissao.MenuRestricao);
        }

        private (bool flowControl, ERetorno value) ValidacoesCondutor(Condutor condutor, Veiculo veiculo, Requisicao requisicao)
        {
            if (condutor == null)
                return (flowControl: false, value: ERetorno.CondutorNaoLocalizado);

            if (VerificaCNHCondutor(condutor, _permissaoMenuRestricao) == ERetorno.CNHVencida)
                return (flowControl: false, value: ERetorno.CNHVencida);
            if (!ValidarUltimoAbastecimento(condutor, veiculo))
                return (flowControl: false, value: ERetorno.TempoIntervaloCondutorExcedido);
            if (!condutor.status)
                return (flowControl: false, value: ERetorno.CondutorBloqueado);
            return (flowControl: true, value: default);
        }

        private static (bool flowControl, ERetorno value) ValidarSenhaCondutor(Condutor condutor, string senha, string descricaoEntrada)
        {
            var senhaHelper = new SenhaHelper();

            if (!senhaHelper.VerificarTamanhoSenhaMaiorQue2Digitos(senha))
                return (flowControl: false, value: ERetorno.SenhaMinimo2Digitos);

            if (!senhaHelper.ValidaSenha(condutor.Senha, senha, descricaoEntrada))
                return (flowControl: false, value: ERetorno.SenhaIncorreta);
            return (flowControl: true, value: default);
        }

        private bool ValidarUltimoAbastecimento(Condutor condutor, Veiculo veiculo)
        {
            if (ValidarDataUltimoAbastecimento(condutor) && veiculo.tipocomb_veiculo != 4 && veiculo.liberaVeiculo == 0)
                return false;
            return true;
        }

        private static bool ValidarDataUltimoAbastecimento(Condutor condutor)
        {
            return condutor.IntervaloAbastecimento != 0 && condutor.UltimoAbastecimento != -1 && condutor.UltimoAbastecimento < condutor.IntervaloAbastecimento;
        }

        public ERetorno VerificaCNHCondutor(Condutor condutor, PermissaoXCliente permissao)
        {
            if (condutor.tipoRestricaoValidadeCnh && condutor.ValidadeCNH.AddDays(condutor.ToleranciaCnhVencida) < DateTime.Today && permissao != null)
                return ERetorno.CNHVencida;
            return ERetorno.EmProcesso;
        }
    }
}
