using DomianLayer.Models.OrderModule;

namespace Service.Specifications
{
    public class OrderSpecifications : BaseSpecifications<Order, Guid>
    {
        public OrderSpecifications(string Email) : base(o => o.buyerEmail == Email)
        {
            AddInclude(o => o.DeliveryMethod);
            AddInclude(o => o.items);
            AddOrderByDescending(o => o.orderDate);

        }
        public OrderSpecifications(Guid Id) : base(o => o.Id == Id)
        {
            AddInclude(o => o.DeliveryMethod);
            AddInclude(o => o.items);
        }
    }
}
