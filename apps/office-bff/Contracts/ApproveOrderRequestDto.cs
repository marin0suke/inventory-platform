namespace Office.Bff.Contracts;

public record ApproveOrderRequestDto(Guid OrderId, string ApprovedBy, decimal expectedTotal); // phase 2 7.6. happy path.
