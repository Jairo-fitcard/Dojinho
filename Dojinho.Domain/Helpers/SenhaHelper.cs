using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Dojinho.Domain.Helpers
{
    public class SenhaHelper
    {
        public static bool ComparaVerificandoHASH(string senha, string hashParaComparar)
        {
            if (string.IsNullOrEmpty(senha) || string.IsNullOrEmpty(hashParaComparar))
                return false;
            senha = GetMD5Hash(senha);
            hashParaComparar = GetMD5Hash(hashParaComparar);

            if (senha.ToLower() == hashParaComparar.ToLower()) return true;
            return false;
        }

        public static string GetMD5Hash(string input)
        {
            if (IsHash(input))
                return input;
            var md5 = MD5.Create();
            var inputBytes = Encoding.ASCII.GetBytes(input);
            var hash = md5.ComputeHash(inputBytes);

            var stringBuilder = new StringBuilder();
            for (int contador = 0; contador < hash.Length; contador++)
            {
                stringBuilder.Append(hash[contador].ToString("X2"));
            }
            return stringBuilder.ToString();
        }

        public static bool IsHash(string valor)
        {
            var regex = new Regex("[0-9a-fA-F]{32}");
            if (regex.IsMatch(valor))
                return true;
            return false;
        }
        public bool ValidaSenha(string senhaCondutor, string senha, string descricaoEntrada)
        {
            if (VerificaClienteManual(descricaoEntrada, senhaCondutor) || SenhaHelper.ComparaVerificandoHASH(senhaCondutor, senha) || VerificarSenhaAntigaVaziaParaCadastrarNovaSenha(senhaCondutor, senha))
                return true;
            return false;
        }
        public bool VerificarTamanhoSenhaMaiorQue2Digitos(string senha)
        {
            if (!string.IsNullOrEmpty(senha) && senha.Length >= 2)
                return true;
            return false;
        }
        private bool VerificaClienteManual(string descricaoEntrada, string senhaCondor)
        {
            if (descricaoEntrada == "MANUAL" && senhaCondor == "998877")
                return true;
            return false;
        }
        public static bool VerificarSenhaAntigaVaziaParaCadastrarNovaSenha(string condutor, string senha)
        {
            return string.IsNullOrEmpty(condutor) && !string.IsNullOrEmpty(senha);
        }
    }
}
