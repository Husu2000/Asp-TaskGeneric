using StoreAppPanel.Domain.Entites.Abstracts;

namespace StoreAppPanel.Domain.Entites.Concretes;

public class Category : BaseEntity
{
        public string? Name { get; set; }

    public List<Product>? Products { get; set; }
}

