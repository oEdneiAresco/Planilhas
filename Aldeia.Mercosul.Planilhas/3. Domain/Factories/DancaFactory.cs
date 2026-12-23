using Aldeia.Mercosul.Planilhas.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aldeia.Mercosul.Planilhas.Domain
{
    public static class DancaFactory
    {
        public static Danca Criar(string nomeDanca)
        {
            // Guarda informação de ambiente de desenvolvimento
            // 
            bool _ambienteDeDesenvolvimento = Properties.Settings.Default.AmbienteDeDesenvolvimento;

            if (string.IsNullOrWhiteSpace(nomeDanca))
                throw new ArgumentException("Dança inválida");

            nomeDanca = nomeDanca.Trim().ToUpper();

            switch (nomeDanca)
            {
                case "ANU":
                    return CriarAnu();

                default:
                    if (_ambienteDeDesenvolvimento) return new Danca("Qualquer", new IQuesitoAvaliacao[] {
                                                                                                        new HarmoniaAnu(),
                                                                                                        new CorrecaoAnu(),
                                                                                                        new InterpretacaoAnu()
                                                                                                    });;
                    
                    throw new NotImplementedException(
                        $"Tipo de dança não suportado: {nomeDanca}");
            }
        }

        private static Danca CriarAnu()
        {
            return new Danca(
                "ANU",
                new IQuesitoAvaliacao[]
                {
                    new CorrecaoAnu(),
                    new HarmoniaAnu(),
                    new InterpretacaoAnu()
                });
        }
    }
}
