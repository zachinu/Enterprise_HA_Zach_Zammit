using Common.Models;
using EventFlow.Services.PosterLayouts;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EventFlow.Services.DocumentGeneration
{
    public class ProgrammeGenerator : IDocumentGenerator
    {
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null)
        {
            var sessions = eventItem.Sessions.OrderBy(s => s.StartTime).ToList();
            string price = eventItem.TicketPrice == 0 ? "Free" : "€" + eventItem.TicketPrice.ToString("0.00");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(50);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header().Column(header =>
                    {
                        header.Item().Text("EVENT PROGRAMME").FontSize(10).Bold().FontColor(Colors.Grey.Darken1);
                        header.Item().Text(eventItem.Title).FontSize(24).Bold();
                        header.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    });

                    page.Content().PaddingVertical(15).Column(col =>
                    {
                        col.Spacing(12);
                        col.Item().Text(eventItem.Description);

                        col.Item().Text(text =>
                        {
                            text.Span("Date: ").SemiBold();
                            text.Span(eventItem.Date.ToString("dddd, dd MMMM yyyy, HH:mm"));
                        });
                        col.Item().Text(text =>
                        {
                            text.Span("Venue: ").SemiBold();
                            text.Span(eventItem.Venue);
                        });
                        col.Item().Text(text =>
                        {
                            text.Span("Organiser: ").SemiBold();
                            text.Span(eventItem.Organiser);
                            text.Span("    Category: ").SemiBold();
                            text.Span(eventItem.Category);
                            text.Span("    Tickets: ").SemiBold();
                            text.Span(price);
                        });

                        col.Item().PaddingTop(10).Text("Sessions").FontSize(16).Bold();

                        if (sessions.Count == 0)
                        {
                            col.Item().Text("No sessions scheduled yet.").Italic();
                        }
                        else
                        {
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(95);
                                    columns.RelativeColumn(3);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(1);
                                });

                                table.Header(h =>
                                {
                                    h.Cell().Element(HeaderCell).Text("Time");
                                    h.Cell().Element(HeaderCell).Text("Session");
                                    h.Cell().Element(HeaderCell).Text("Speaker");
                                    h.Cell().Element(HeaderCell).Text("Room");
                                });

                                foreach (var s in sessions)
                                {
                                    table.Cell().Element(BodyCell).Text(s.StartTime.ToString("HH:mm") + " – " + s.EndTime.ToString("HH:mm"));
                                    table.Cell().Element(BodyCell).Text(s.Title);
                                    table.Cell().Element(BodyCell).Text(s.Speaker);
                                    table.Cell().Element(BodyCell).Text(s.Room);
                                }
                            });
                        }
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
                });
            }).GeneratePdf();
        }

        private static IContainer HeaderCell(IContainer container)
        {
            return container.Background(Colors.Grey.Lighten3).Padding(6).DefaultTextStyle(x => x.SemiBold());
        }

        private static IContainer BodyCell(IContainer container)
        {
            return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6);
        }
    }
}