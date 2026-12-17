using System;
using System.Collections.Generic;

namespace filestoringAPI.Models;

public partial class File
{
    public Guid Id { get; set; }

    public byte[]? FileData { get; set; }

    public string? FileName { get; set; }

    public string? ContentType { get; set; }

    public DateTime? RegTime { get; set; }
}
