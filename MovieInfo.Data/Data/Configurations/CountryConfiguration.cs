using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieInfo.Core.Models;

namespace MovieInfo.Data.Data.Configurations;

public sealed class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.HasKey(country => country.Id);
        builder.Property(country => country.Name)
            .IsRequired()
            .HasMaxLength(100);
        builder.HasIndex(country => country.Name).IsUnique();
    }
}