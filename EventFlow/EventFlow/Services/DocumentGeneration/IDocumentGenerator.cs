using Common.Models;
using EventFlow.Services.PosterLayouts;

namespace EventFlow.Services.DocumentGeneration
{
    public interface IDocumentGenerator
    {
        byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null);
    }
}