namespace SharedKernel.Requests;

public sealed record Request
(
    int Limit = 10,
    int Offset = 0
);