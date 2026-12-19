namespace Bison.Core.IServices;

using System.Collections.Generic;
using Bison.Core.Entities;

public interface IObservationFilterService
{
    List<Observation> Filter(Taxon? root, IEnumerable<Observation> observations);
    List<Observation> FilterAndPaginate(Taxon? root, IEnumerable<Observation> observations, int page);
}