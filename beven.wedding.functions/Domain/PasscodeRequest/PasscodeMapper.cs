namespace beven.wedding.functions.Domain.PasscodeRequest;

public static class PasscodeMapper
{
    public static PasscodeData MapDtoToData(PasscodeRequestDto dto)
    {
        return new PasscodeData
        {
            FirstName = dto.FirstName,
            LastName  = dto.LastName
        };
    }
}