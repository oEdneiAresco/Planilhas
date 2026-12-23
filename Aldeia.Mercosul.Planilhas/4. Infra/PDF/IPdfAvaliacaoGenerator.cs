using Aldeia.Mercosul.Planilhas.Domain;

namespace Aldeia.Mercosul.Planilhas.Infra
{
    public interface IPdfAvaliacaoGenerator
    {
        void Gerar(
            Grupo grupo,
            Danca danca,
            TipoAvaliacao tipo,
            string diretorioSaida,
            bool criarSubpastas);
    }
}