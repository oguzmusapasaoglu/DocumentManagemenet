using System.Text.Json.Serialization;

namespace DocumentManagemenet.Core.Common.Base;

public class BaseModel
{
    public string Id { get; set; }
    public int ActivationStatus { get; set; }
}
public class ExtendBaseModel : BaseModel
{
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdateDate { get; set; }
}
public class BaseFilterModel
{
    [JsonIgnore]
    public PaginationRequest paginationRequest { get; set; }
}