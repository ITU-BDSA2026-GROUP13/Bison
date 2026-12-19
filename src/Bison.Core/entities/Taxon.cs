namespace Bison.Core.Entities;

using System.Collections.Generic;

public class Taxon
{
    public long TaxonId { get; set; }
    public string dwc_TaxonID { get; set; } // The very long Id
    public string? VernacularName { get; set; } //The name in danish
    public Taxon? Parent { get; set; }
    public List<Taxon> Children { get; set; } = new();


    public bool isSubTaxon(Taxon ancestor)
    {
        if (this == ancestor) return true;
        if (Parent == null) return false;
        return Parent.isSubTaxon(ancestor);
    }
}