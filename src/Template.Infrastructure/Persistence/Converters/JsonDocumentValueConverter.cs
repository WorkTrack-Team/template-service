using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Template.Infrastructure.Persistence.Converters;

/// <summary>
/// Конвертер для преобразования JsonDocument в string для хранения в БД.
/// Правильно управляет жизненным циклом JsonDocument для предотвращения утечек памяти.
/// </summary>
public sealed class JsonDocumentValueConverter : ValueConverter<JsonDocument, string>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="JsonDocumentValueConverter"/>.
    /// </summary>
    public JsonDocumentValueConverter()
        : base(
            // To DB: JsonDocument -> string
            v => v.RootElement.GetRawText(),
            // From DB: string -> JsonDocument
            v => JsonDocument.Parse(v, new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true,
            }))
    {
    }
}
