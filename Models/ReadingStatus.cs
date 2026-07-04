namespace la_library.Models;

/// <summary>
/// Captures the current state of the book
/// </summary>
public enum ReadingStatus
{
    /// <summary>
    /// Used as default.
    /// </summary>
    None = 0,
    
    /// <summary>
    /// The book was not started.
    /// </summary>
    Unread = 1,

    /// <summary>
    /// The book is currently read.
    /// </summary>
    Reading = 2,
    
    /// <summary>
    /// The book has been read to the end or aborted.
    /// </summary>
    Finished = 3,
}