using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;

namespace Xena.Ubl21.Tdd.Builders;

/// <summary>The parties of the header of a Tax Data Document, made of Peppol participant identifiers.</summary>
public static class TddParties
{
    /// <summary>A party of an endpoint: <c>cbc:EndpointID</c> of the identifier, its ICD as the <c>schemeID</c> (the reporting and receiving party).</summary>
    public static PartyType Endpoint(PeppolParticipantId id)
    {
        ArgumentNullException.ThrowIfNull(id);
        return new PartyType { EndpointID = new EndpointIDType(id.IdPart ?? string.Empty) { SchemeID = id.SchemeIdPart } };
    }

    /// <summary>A party of an identification: <c>cac:PartyIdentification/cbc:ID</c> of the identifier, its ICD as the <c>schemeID</c> (the reporter's representative).</summary>
    public static PartyType Identification(PeppolParticipantId id)
    {
        ArgumentNullException.ThrowIfNull(id);
        return new PartyType
        {
            PartyIdentification = [new PartyIdentificationType { ID = new IDType(id.IdPart ?? string.Empty) { SchemeID = id.SchemeIdPart } }],
        };
    }
}
