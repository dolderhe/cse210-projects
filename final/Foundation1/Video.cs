class Video
{
    private string _videoTitle;
    private string _videoAuthor;
    private int _videoLength; // In seconds

    private List<string> _videoComments = new List<string>();

    public Video(string title, string author, int length)
    {
        _videoAuthor = author;
        _videoTitle = title;
        _videoLength = length;
    }

    public int CommentCount()
    {
        return _videoComments.Count;
    }

    public void SetAuthor(string author)
    {
        _videoAuthor = author;
    }

    public void AddToList(string comment)
    {
        _videoComments.Add(comment);
    }

    public List<string> GetList()
    {
        return _videoComments;
    }

    public void PrintVideoInfo()
    {
        Console.WriteLine($"{_videoTitle} by {_videoAuthor} lasts {_videoLength} seconds");
        foreach(string comment in _videoComments)
        {
            Console.WriteLine($"  -{comment}");
        }
    }

}