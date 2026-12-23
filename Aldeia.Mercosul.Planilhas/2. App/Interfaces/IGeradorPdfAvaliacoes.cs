using Aldeia.Mercosul.Planilhas.Domain;
using System.Collections.Generic;

namespace Aldeia.Mercosul.Planilhas.App
{
    public interface IGeradorPdfAvaliacoes
    {
        void Gerar(
            IEnumerable<Grupo> grupos,
            string diretorioSaida,
            bool criarSubpastas);
    }
}