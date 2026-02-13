using System;

class Post
{
    public string Text;
    public int Likes;
    public string[] Comments = new string[0];

    public void SetPost(string text)
    {
        Text = text;
        Likes = 0;
        Comments = new string[0];
    }

    public void AddLike()
    {
        Likes++;
    }

    public void AddComment(string comment)
    {
        Array.Resize(ref Comments, Comments.Length + 1);
        Comments[Comments.Length - 1] = comment;
    }

    public string GetInfo()
    {
        string allComments = "";
        for (int i = 0; i < Comments.Length; i++)
        {
            allComments += Comments[i] + "\n";
        }
        return $"Text = {Text}\nLikes : {Likes}\n\nComments : \n{allComments}";
    }
}

