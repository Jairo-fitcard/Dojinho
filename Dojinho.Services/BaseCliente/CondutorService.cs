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

        public CondutorService(ICondutorRepository condutorRepository,
                               IPermissaoXClienteService permissaoXClienteService,
                               IVeiculoService veiculoService)
        {
            _condutorRepository = condutorRepository;
            _permissaoXClienteService = permissaoXClienteService;
            _veiculoService = veiculoService;

        }

        public ERetorno ValidarCondutor(Condutor condutor, string senha, string bancoCliente, string descricaoEntrada, int codigoCliente, Veiculo veiculo, Requisicao requisicao)
        {
            var permissaoMenuRestricao = _permissaoXClienteService.ObterPermissao(codigoCliente, Permissao.MenuRestricao);
            var senhaHelper = new SenhaHelper();

            if (condutor == null)
                return ERetorno.CondutorNaoLocalizado;

            if (VerificaCNHCondutor(condutor, permissaoMenuRestricao, requisicao) == ERetorno.CNHVencida)
                return ERetorno.CNHVencida;
            if (!condutor.status)
                return ERetorno.CondutorBloqueado;
            if (!senhaHelper.VerificarTamanhoSenhaMaiorQue2Digitos(senha))
                return ERetorno.SenhaMinimo2Digitos;

            if (!senhaHelper.ValidaSenha(condutor.Senha, senha, descricaoEntrada))
                return ERetorno.SenhaIncorreta;

            if (!ValidarUltimoAbastecimento(condutor, veiculo))
                return ERetorno.TempoIntervaloCondutorExcedido;
            if (SenhaHelper.VerificarSenhaAntigaVaziaParaCadastrarNovaSenha(condutor.Senha, senha))
                _condutorRepository.CadastrarSenha(condutor, senha, bancoCliente);

            _veiculoService.AtualizarFlagLiberaVeiculo(veiculo, bancoCliente);
            return ERetorno.EmProcesso;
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

        public ERetorno VerificaCNHCondutor(Condutor condutor, PermissaoXCliente permissao, Requisicao requisicao)
        {
            if (condutor.tipoRestricaoValidadeCnh && condutor.ValidadeCNH.AddDays(condutor.ToleranciaCnhVencida) < DateTime.Today && permissao != null)
                return ERetorno.CNHVencida;
            return ERetorno.EmProcesso;
        }
    }
}
