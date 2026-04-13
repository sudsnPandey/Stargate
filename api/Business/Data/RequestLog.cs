using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel.DataAnnotations.Schema;

namespace StargateAPI.Business.Data
{
    [Table("RequestLog")]
    public class RequestLog
    {
        public int Id { get; set; }

        public string RequestType { get; set; } = string.Empty;

        public string RequestData { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; }

        public bool Success { get; set; }

        public string? ErrorMessage { get; set; }
    }

    public class RequestLogConfiguration : IEntityTypeConfiguration<RequestLog>
    {
        public void Configure(EntityTypeBuilder<RequestLog> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.RequestType).HasMaxLength(200);
            builder.Property(x => x.RequestData).HasMaxLength(4000);
            builder.Property(x => x.ErrorMessage).HasMaxLength(4000);
        }
    }
}