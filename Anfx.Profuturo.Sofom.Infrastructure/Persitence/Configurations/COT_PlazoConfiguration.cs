using Anfx.Profuturo.Sofom.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;

namespace Anfx.Profuturo.Sofom.Infrastructure.Persitence.Configurations;

public partial class COT_PlazoConfiguration : IEntityTypeConfiguration<COT_Plazo>
{
    public void Configure(EntityTypeBuilder<COT_Plazo> entity)
    {

        entity.ToTable("COT_Plazo");

        entity.HasKey(e => e.Id)
            .HasName("PK_Plazo");

        entity.Property(e => e.Id)
            .HasColumnName("IdPlazo")
            .ValueGeneratedNever();

        OnConfigurePartial(entity);
    }

    partial void OnConfigurePartial(EntityTypeBuilder<COT_Plazo> entity);
}
