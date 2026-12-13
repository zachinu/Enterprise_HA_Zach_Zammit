using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EventFlow.Services.PosterLayouts
{
    public class MinimalLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            string price = eventItem.TicketPrice == 0 ? "Free" : "€" + eventItem.TicketPrice.ToString("0.00");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(70);
                    page.DefaultTextStyle(x => x.FontSize(12).FontColor(Colors.Black));

                    page.Content().Column(col =>
                    {
                        col.Spacing(6);
                        col.Item().Text(eventItem.Title).FontSize(26).Bold();
                        col.Item().Text(eventItem.Date.ToString("dd MMMM yyyy, HH:mm")).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingTop(30).Text(eventItem.Description);

                        col.Item().PaddingTop(40).Text(eventItem.Venue);
                        col.Item().Text(eventItem.Category);
                        col.Item().Text("Organised by " + eventItem.Organiser);
                        col.Item().Text(price);
                    });
                });
            }).GeneratePdf();
        }
    }
}