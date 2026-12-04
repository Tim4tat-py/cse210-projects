using System.ComponentModel.DataAnnotations;
using System.Globalization;

public class Video
{
    public string _title;
    public string _author;
    public int _length;

    public List<Comment> _comment = new List<Comment>(); 

    public int GetCommentNumber()
    {
        int number = _comment.Count;
        return number;
    }
}