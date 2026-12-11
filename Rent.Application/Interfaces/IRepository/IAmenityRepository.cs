using Rent.Contracts.DTOs.Owner;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rent.Application.Interfaces.IRepository
{
    public interface IAmenityRepository
    {
        Task<List<AmenityResponse>> GetAllAmenityAsync(int propId, int floorId);
    }
}
