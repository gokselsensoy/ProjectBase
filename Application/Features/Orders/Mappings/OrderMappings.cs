using Application.Features.Orders.DTOs;
using Domain.Entities;
using System.Linq.Expressions;

namespace Application.Features.Orders.Mappings
{
    /// <summary>
    /// Elle yazılmış Entity -> DTO dönüşümleri (AutoMapper yerine).
    /// Bir alan adı değişirse hata çalışma anında değil, derleme anında yakalanır.
    /// </summary>
    public static class OrderMappings
    {
        /// <summary>
        /// EF Core sorgularında Select() içinde kullanılır; SQL'e çevrilir ve veritabanından
        /// sadece DTO'nun ihtiyaç duyduğu kolonlar çekilir (AutoMapper ProjectTo'nun karşılığı).
        /// </summary>
        public static readonly Expression<Func<Order, OrderDto>> Projection = o => new OrderDto
        {
            Id = o.Id,
            CustomerId = o.CustomerId,
            Status = o.Status.ToString(),
            CreatedDate = o.CreatedDate,
            Street = o.ShippingAddress.Street,
            City = o.ShippingAddress.City,
            ZipCode = o.ShippingAddress.ZipCode,
            OrderItems = o.OrderItems
                .Select(i => new OrderItemDto { ProductId = i.ProductId, Quantity = i.Quantity, Price = i.Price })
                .ToList()
        };

        /// <summary>Bellekteki bir aggregate'i DTO'ya çevirir (ör. komut sonucu döndürürken).</summary>
        public static OrderDto ToDto(this Order order) => CompiledProjection(order);

        // Expression'ı her çağrıda derlemek pahalıdır; bir kez derleyip saklıyoruz.
        private static readonly Func<Order, OrderDto> CompiledProjection = Projection.Compile();
    }
}
