//Erica Cristina Silva Chagas

using AcademiaDoZe.Domain.Exceptions;
using AcademiaDoZe.Domain.Services;
namespace AcademiaDoZe.Domain.ValueObjects
{
    public record Arquivo
    {
        public byte[] Conteudo { get; }
        private Arquivo(byte[] conteudo)
        {
            Conteudo = conteudo;
        }
        public static Arquivo Criar(byte[] conteudo, string tipoArquivo)
        {
            if (conteudo == null || conteudo.Length == 0)
                throw new DomainException("ARQUIVO_VAZIO");

            if (NormalizadoService.TextoVazioOuNulo(tipoArquivo))
                throw new DomainException("ARQUIVO_TIPO_OBRIGATORIO");

            // Extrai extensão caso seja um nome de arquivo
            string extensao = tipoArquivo.StartsWith(".")
                ? tipoArquivo.ToLower()
                : System.IO.Path.GetExtension(tipoArquivo).ToLower();

            var tiposPermitidos = new[] { ".jpg", ".jpeg", ".png", ".pdf", ".docx" };
            if (!tiposPermitidos.Contains(extensao))
                throw new DomainException("ARQUIVO_TIPO_INVALIDO");

            const int tamanhoMaximoBytes = 5 * 1024 * 1024; // 5MB
            if (conteudo.Length > tamanhoMaximoBytes)
                throw new DomainException("ARQUIVO_TIPO_TAMANHO");

            return new Arquivo(conteudo);
        }

        public static object Criar(byte[] conteudo)
        {
            throw new NotImplementedException();
        }
    }
}