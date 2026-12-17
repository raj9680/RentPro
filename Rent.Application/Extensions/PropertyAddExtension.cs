using Rent.Contracts.DTOs.Owner;
using Rent.Domain.Entities;

namespace Rent.Application.Extensions
{
    public static class PropertyAddExtension
    {
        public static Property ToProperty(this PropertyAddRequest property)
        {
            return new Property
            {
                Id = property.Id,
                Name = property.Name,
                Address = property.Address,
                PinCode = property.PinCode,
                City = property.City,
                State = property.State,
                Status = Domain.Enums.Status.Active,
                Description = property.Description
            };
        }
    }
}
