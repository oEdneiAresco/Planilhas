
using Aldeia.Mercosul.Planilhas.Domain;
using System;
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Aldeia.Mercosul.Planilhas.Infra
{
    public class PdfAvaliacaoGenerator : IPdfAvaliacaoGenerator
    {
        public void Gerar(
            Grupo grupo,
            Danca danca,
            TipoAvaliacao tipo,
            string diretorioSaida,
            bool criarSubpastas)
        {
            if (grupo == null)
                throw new ArgumentNullException("grupo");

            if (danca == null)
                throw new ArgumentNullException("danca");

            if (string.IsNullOrWhiteSpace(diretorioSaida))
                throw new ArgumentException("Diretório de saída inválido.");

            string nomeGrupo = LimparNomeArquivo(grupo.Nome);

            string nomeDanca = LimparNomeArquivo(danca.Nome);

            string pastaDestino = diretorioSaida;

            if (criarSubpastas)
            {
                pastaDestino = Path.Combine(
                    diretorioSaida,
                    nomeGrupo);
            }

            if (!Directory.Exists(pastaDestino))
                Directory.CreateDirectory(pastaDestino);


            if (!Directory.Exists(pastaDestino))
                Directory.CreateDirectory(pastaDestino);

            string nomeArquivo = string.Format(
                "{0}_{1}_{2}.pdf",
                nomeGrupo,
                nomeDanca,
                tipo);

            string caminhoCompleto = Path.Combine(
                pastaDestino,
                nomeArquivo);

            GerarDocumento(grupo, danca, tipo, caminhoCompleto);
        }

        private void GerarDocumento(
            Grupo grupo,
            Danca danca,
            TipoAvaliacao tipo,
            string caminho)
        {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);

                    page.Content()
                        .AlignCenter()
                        .AlignMiddle()
                        .Text("Ficha de avaliação - " + tipo)
                        .FontSize(20);
                });
            })
            .GeneratePdf(caminho);
        }

        private string LimparNomeArquivo(string nome)
        {
            foreach (char caractere in Path.GetInvalidFileNameChars())
                nome = nome.Replace(caractere, '_');

            return nome.Trim();
        }
    }
}
