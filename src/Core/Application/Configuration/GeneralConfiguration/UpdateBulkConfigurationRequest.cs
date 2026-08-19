namespace MyApi.Application.Configuration;
public class UpdateBulkConfigurationRequest
{
    public List<ConfigurationUpdateRequest> configurations { get; set; } = default!;
}