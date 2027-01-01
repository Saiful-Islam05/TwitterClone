using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces
{
    public interface ITweetService
    {
        FeedPageDto GetFeed(int page, int pageSize);

        TweetDto? CreateTweet(Guid userId, CreateTweetDto createTweetDto);

       
        TweetDto? GetTweetById(Guid id);

       
        TweetDto? UpdateTweet(Guid id, UpdateTweetDto updateTweetDto);

        bool DeleteTweet(Guid id);

      
        List<TweetDto> GetTweets(Guid? userId = null);
    }
}