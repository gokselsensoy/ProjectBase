using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <summary>
    /// Bilerek boş: Entity Id'leri artık ValueGeneratedNever (uygulamada üretiliyor). Veritabanı şeması
    /// değişmez, sadece EF model snapshot'ı güncellenir. Bu migration olmadan EF, Migrate()/database update
    /// sırasında "bekleyen model değişikliği var" (PendingModelChangesWarning) hatası verir.
    /// </summary>
    public partial class IdsGeneratedByApplication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
