
using Aldeia.Mercosul.Planilhas.Domain;
using Aldeia.Mercosul.Planilhas.Infra;
using System.Collections.Generic;

namespace Aldeia.Mercosul.Planilhas.App
{
    public class GerarAvaliacoesPdfUseCase
    {
        private readonly IPdfAvaliacaoGenerator _pdfGenerator;

        public GerarAvaliacoesPdfUseCase(
            IPdfAvaliacaoGenerator pdfGenerator)
        {
            _pdfGenerator = pdfGenerator;
        }

        public void Executar(
            IEnumerable<Grupo> grupos,
            string diretorioSaida,
            bool criarSubpastas)
        {
            foreach (var grupo in grupos)
            {
                foreach (var danca in grupo.Dancas)
                {
                    GerarTresAvaliacoes(
                        grupo,
                        danca,
                        diretorioSaida,
                        criarSubpastas);
                }
            }
        }

        private void GerarTresAvaliacoes(
            Grupo grupo,
            Danca danca,
            string diretorioSaida,
            bool criarSubpastas)
        {
            Gerar(grupo, danca, TipoAvaliacao.Correcao,
                diretorioSaida, criarSubpastas);

            Gerar(grupo, danca, TipoAvaliacao.Harmonia,
                diretorioSaida, criarSubpastas);

            Gerar(grupo, danca, TipoAvaliacao.Interpretacao,
                diretorioSaida, criarSubpastas);
        }

        private void Gerar(
            Grupo grupo,
            Danca danca,
            TipoAvaliacao tipo,
            string diretorioSaida,
            bool criarSubpastas)
        {
            _pdfGenerator.Gerar(
                grupo,
                danca,
                tipo,
                diretorioSaida,
                criarSubpastas);
        }
    }
}
