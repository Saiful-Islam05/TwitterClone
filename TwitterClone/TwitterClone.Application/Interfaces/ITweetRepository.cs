using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Interfaces
{
    public interface ITweetRepository
    {
        Tweet AddTweet(Tweet tweet);

        Tweet UpdateTweet(Tweet tweet);

        Tweet? GetTweetById(Guid id);

        bool DeleteTweet(Guid id);

        public List<Tweet> GetTweets();

        List<Tweet> GetTweetsByUserId(Guid userId);
        int DeleteTweetsByUserId(Guid userId);
        List<Tweet> GetFeed(int skip, int take);
    }
}
