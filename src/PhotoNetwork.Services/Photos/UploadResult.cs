namespace PhotoNetwork.Services.Photos;

// Резултатът от качване: или Id на новата снимка, или грешка за показване във формата.
public class UploadResult
{
    public int? PhotoId { get; private init; }

    // Името на полето във формата, към което се отнася грешката ("file", "GenreId").
    public string? ErrorField { get; private init; }

    public string? ErrorMessage { get; private init; }

    public bool Succeeded => PhotoId != null;

    public static UploadResult Success(int photoId)
    {
        return new UploadResult { PhotoId = photoId };
    }

    public static UploadResult Failure(string field, string message)
    {
        return new UploadResult { ErrorField = field, ErrorMessage = message };
    }
}
