using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Core.Models;

public class Review
{
    public int Id { get; set; }
    public string ReviewerName { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; }

    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;
}