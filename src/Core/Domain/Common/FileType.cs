using System.ComponentModel;

namespace MyApi.Domain.Common;

public enum FileType
{
    [Description(".jpg,.png,.jpeg,.webp,.bmp")]
    Image
}