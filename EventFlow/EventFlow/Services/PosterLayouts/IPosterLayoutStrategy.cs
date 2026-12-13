using Common.Models;

namespace EventFlow.Services.PosterLayouts
{
    public interface IPosterLayoutStrategy
    {
        byte[] GeneratePoster(Event eventItem);
    }
}