

namespace LADOapi.Models;

public class DirectoryModel
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Path { get; set; }
    public Status Status { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreationDate { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime LastModifiedDate { get; set; }
    public FileType Type { get; set; }
    public Byte[]? Size { get; set; }
    public List<DirectoryModel>? SubDirectories { get; set; }
    public List<FileModel>? Files { get; set; }
    public bool hasParent { get; set; }
    public int? ParentDirectoryId { get; set; }
}
