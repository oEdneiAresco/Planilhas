
using Aldeia.Mercosul.Planilhas.Domain;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Aldeia.Mercosul.Planilhas.Infra
{
    public class PdfCorrecaoAnu
    {
        public void Gerar(Grupo grupo, string caminho)
        {
            if (grupo == null)
                throw new System.ArgumentNullException("grupo");

            Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(0);

                    page.Content()
                        .Column(column =>
                        {
                            column.Item().Element(container =>
                                ComporCabecalho(container, grupo));
                        });
                });
            })
            .GeneratePdf(caminho);
        }

        private void ComporCabecalho(IContainer container, Grupo grupo)
        {
            container
                .Border(1)
                .Column(column =>
                {
                    // Primeira faixa: título do evento
                    column.Item()
                        .BorderBottom(1)
                        .PaddingVertical(7)
                        .AlignCenter()
                        .Text("Encontro de Artes e Tradição Gaúcha - ENART")
                        .FontSize(16)
                        .Bold();

                    // Segunda faixa: modalidade
                    column.Item()
                        .BorderBottom(1)
                        .PaddingVertical(5)
                        .AlignCenter()
                        .Text("Modalidade: DANÇAS TRADICIONAIS")
                        .FontSize(14);

                    // Terceira faixa: dança
                    column.Item()
                        .BorderBottom(1)
                        .PaddingVertical(4)
                        .AlignCenter()
                        .Text("ANU")
                        .FontSize(14)
                        .Bold()
                        .Italic();

                    // Quarta faixa: identificação do grupo
                    column.Item()
                        .PaddingVertical(7)
                        .PaddingHorizontal(3)
                        .Row(row =>
                        {
                            row.RelativeItem(1)
                                .AlignLeft()
                                .Text(text =>
                                {
                                    text.Span("Entidade: ").Bold();
                                    text.Span(grupo.Nome);
                                });

                            row.RelativeItem(1)
                                .AlignCenter()
                                .Text(text =>
                                {
                                    text.Span("Cidade: ").Bold();
                                    text.Span(grupo.Cidade);
                                });

                            row.RelativeItem(1)
                                .AlignRight()
                                .Text(text =>
                                {
                                    text.Span("RT: ").Bold();
                                    text.Span(grupo.Regiao);
                                });
                        });
                });
        }
    }
}
