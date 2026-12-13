using Common.Models;
using EventFlow.Services.PosterLayouts;

namespace EventFlow.Services.DocumentGeneration
{
    public class PosterGenerator : IDocumentGenerator
    {
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null)
        {
            if (layoutStrategy == null)
            {
                throw new ArgumentException("A poster needs a layout strategy");
            }

            return layoutStrategy.GeneratePoster(eventItem);
        }
    }
}