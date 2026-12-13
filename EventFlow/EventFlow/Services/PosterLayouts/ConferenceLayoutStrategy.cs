using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EventFlow.Services.PosterLayouts
{
    public class ConferenceLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            string price = eventItem.TicketPrice == 0 ? "Free" : "€" + eventItem.TicketPrice.ToString("0.00");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(0);
                    page.DefaultTextStyle(x => x.FontSize(12).FontColor(Colors.Grey.Darken4));

                    page.Header().Background(Colors.Blue.Darken4).Padding(45).Column(header =>
                    {
                        header.Spacing(8);
                        header.Item().Text(eventItem.Category.ToUpper()).FontSize(14).Bold().FontColor(Colors.Amber.Medium);
                        header.Item().Text(eventItem.Title).FontSize(40).ExtraBold().FontColor(Colors.White);
                        header.Item().Text(eventItem.Date.ToString("dd MMMM yyyy · HH:mm")).FontSize(16).FontColor(Colors.Blue.Lighten4);
                    });

                    page.Content().Padding(45).Column(col =>
                    {
                        col.Spacing(20);
                        col.Item().Text(eventItem.Description).FontSize(14);

                        col.Item().Row(row =>
                        {
                            row.Spacing(12);
                            row.RelativeItem().Element(c => InfoBox(c, "VENUE", eventItem.Venue));
                            row.RelativeItem().Element(c => InfoBox(c, "ORGANISER", eventItem.Organiser));
                        });
                        col.Item().Row(row =>
                        {
                            row.Spacing(12);
                            row.RelativeItem().Element(c => InfoBox(c, "CATEGORY", eventItem.Category));
                            row.RelativeItem().Element(c => InfoBox(c, "TICKETS", price));
                        });
                    });
                });
            }).GeneratePdf();
        }

        private static void InfoBox(IContainer container, string label, string value)
        {
            container.Background(Colors.Grey.Lighten3).Padding(14).Column(box =>
            {
                box.Item().Text(label).FontSize(9).Bold().FontColor(Colors.Blue.Darken4);
                box.Item().Text(value).FontSize(14).SemiBold();
            });
        }
    }
}