class Comment
{
    private string _name;
    private string _commentText;

    public Comment(string name, string commentText)
    {
        _name = name;
        _commentText = commentText;
    }

    public string FormatComment()
    {
        return $"{_name}: {_commentText}";
    }


}