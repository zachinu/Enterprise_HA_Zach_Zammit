using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EventFlow.Services.PosterLayouts
{
    public class ProfessionalLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            string price = eventItem.TicketPrice == 0 ? "Free admission" : "€" + eventItem.TicketPrice.ToString("0.00");
            var navy = Colors.Blue.Darken4;
            var gold = Colors.Amber.Darken2;
            var rule = Colors.Grey.Lighten2;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(0);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11).FontColor(Colors.Grey.Darken3));

                    page.Header().Column(header =>
                    {
                        header.Item().Height(10).Background(navy);
                        header.Item().Height(3).Background(gold);
                    });

                    page.Content().PaddingHorizontal(65).PaddingTop(55).Column(col =>
                    {
                        col.Item().AlignCenter().Text(eventItem.Category.ToUpper()).FontSize(10).SemiBold().FontColor(gold);

                        col.Item().PaddingTop(14).Text(text =>
                        {
                            text.AlignCenter();
                            text.Span(eventItem.Title).FontSize(34).Bold().FontColor(navy);
                        });

                        col.Item().PaddingTop(18).AlignCenter().Width(60).LineHorizontal(2).LineColor(gold);

                        col.Item().PaddingTop(18).Text(text =>
                        {
                            text.AlignCenter();
                            text.Span(eventItem.Date.ToString("dddd, d MMMM yyyy")).FontSize(15).SemiBold().FontColor(Colors.Grey.Darken4);
                        });

                        col.Item().PaddingTop(4).Text(text =>
                        {
                            text.AlignCenter();
                            text.Span(eventItem.Date.ToString("HH:mm") + "  ·  " + eventItem.Venue).FontSize(12).FontColor(Colors.Grey.Darken1);
                        });

                        col.Item().PaddingTop(30).PaddingHorizontal(25).Text(text =>
                        {
                            text.AlignCenter();
                            text.Span(eventItem.Description).FontSize(12).FontColor(Colors.Grey.Darken2);
                        });

                        col.Item().PaddingTop(40).Border(1).BorderColor(rule).Column(panel =>
                        {
                            panel.Item().Row(row =>
                            {
                                row.RelativeItem().Element(c => Detail(c, "DATE & TIME", eventItem.Date.ToString("dd MMM yyyy, HH:mm")));
                                row.RelativeItem().BorderLeft(1).BorderColor(rule).Element(c => Detail(c, "VENUE", eventItem.Venue));
                            });

                            panel.Item().BorderTop(1).BorderColor(rule).Row(row =>
                            {
                                row.RelativeItem().Element(c => Detail(c, "ORGANISER", eventItem.Organiser));
                                row.RelativeItem().BorderLeft(1).BorderColor(rule).Element(c => Detail(c, "CATEGORY", eventItem.Category));
                            });

                            panel.Item().Background(navy).PaddingVertical(16).Column(ticket =>
                            {
                                ticket.Item().AlignCenter().Text("TICKET PRICE").FontSize(9).SemiBold().FontColor(Colors.Blue.Lighten3);
                                ticket.Item().AlignCenter().Text(price).FontSize(22).Bold().FontColor(Colors.White);
                            });
                        });
                    });

                    page.Footer().Column(footer =>
                    {
                        footer.Item().PaddingHorizontal(65).PaddingBottom(18).Row(row =>
                        {
                            row.RelativeItem().Text(text =>
                            {
                                text.Span("Presented by ").FontColor(Colors.Grey.Medium);
                                text.Span(eventItem.Organiser).SemiBold().FontColor(Colors.Grey.Darken2);
                            });
                            row.RelativeItem().AlignRight().Text(eventItem.Venue).FontColor(Colors.Grey.Medium);
                        });
                        footer.Item().Height(3).Background(gold);
                        footer.Item().Height(10).Background(navy);
                    });
                });
            }).GeneratePdf();
        }

        private static void Detail(IContainer container, string label, string value)
        {
            container.Padding(16).Column(c =>
            {
                c.Spacing(4);
                c.Item().Text(label).FontSize(8).SemiBold().FontColor(Colors.Grey.Darken1);
                c.Item().Text(value).FontSize(13).SemiBold().FontColor(Colors.Grey.Darken4);
            });
        }
    }
}
