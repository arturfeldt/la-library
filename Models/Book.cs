namespace la_library.Models;

public class Book
{
    /// <summary>
    /// The title of the book in the owned language
    /// </summary>
    public required string Title { get; set; }

    /// <summary>
    /// The name of the author.
    /// </summary>
    // TODO: potential separate table in future
    public required string Author { get; set; }
    
    /// <summary>
    /// Is used to identify each book even if multiple copies are present
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// The unique string to identify each version of a book.
    /// </summary>
    // TODO: research potential types and versions
    public required string Isbn { get; set; }
    
    /// <summary>
    /// The timestamp when this instance was created. <br/>
    /// Is always stored as UTC value.
    /// </summary>
    public DateTime CreatedDateUtc { get; set; }
    
    /// <summary>
    /// The rating of the finished book.
    /// <para/>
    /// Rating starts at 0 and increases in 0.5 steps.
    /// The maximum of the value is 5.
    /// </summary>
    public double Rating { get; set; }
    
    /// <summary>
    /// The current status of the book. 
    /// </summary>
    public ReadingStatus ReadingStatus { get; set; }
}