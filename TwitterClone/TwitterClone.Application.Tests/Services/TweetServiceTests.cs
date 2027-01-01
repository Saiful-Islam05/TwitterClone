using NSubstitute;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Services;
using TwitterClone.Domain.Entities;


namespace TwitterClone.Application.Tests.Services
{
    public class TweetServiceTests
    {
        private readonly ITweetRepository _tweetRepository = Substitute.For<ITweetRepository>();
        private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
        private readonly ILikeRepository _likeRepository = Substitute.For<ILikeRepository>();
        private readonly IBookmarkRepository _bookmarkRepository = Substitute.For<IBookmarkRepository>();
        private readonly IRetweetRepository _retweetRepository = Substitute.For<IRetweetRepository>();

        private readonly TweetService _sut;

        public TweetServiceTests()
        {
            _sut = new TweetService(
                _tweetRepository, _userRepository, _likeRepository,
                _bookmarkRepository, _retweetRepository);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void CreateTweet_WhenContentIsBlank_ReturnsNull(string content)
        {
            var userId = Guid.NewGuid();
            var dto = new CreateTweetDto { Content = content };

            var result = _sut.CreateTweet(userId, dto);

            Assert.Null(result);
            _tweetRepository.DidNotReceive().AddTweet(Arg.Any<Tweet>());
        }

        [Fact]
        public void CreateTweet_WhenContentIsLongerThanMax_ReturnsNull()
        {
            var userId = Guid.NewGuid();
            var tooLong = new string('a', Tweet.MaxContentLength + 1);
            var dto = new CreateTweetDto { Content = tooLong };

            var result = _sut.CreateTweet(userId, dto);

            Assert.Null(result);
        }

        [Fact]
        public void CreateTweet_WhenUserDoesNotExist_ReturnsNull()
        {
            var userId = Guid.NewGuid();
            var dto = new CreateTweetDto { Content = "Hello" };
            _userRepository.GetUserById(userId).Returns((User?)null);

            var result = _sut.CreateTweet(userId, dto);

            Assert.Null(result);
            _tweetRepository.DidNotReceive().AddTweet(Arg.Any<Tweet>());
        }

        [Fact]
        public void CreateTweet_WhenInputIsValid_SavesTrimmedTweet()
        {
            // Arrange
            var user = new User();
            var dto = new CreateTweetDto { Content = "  Hello, world  " };

            _userRepository.GetUserById(user.Id).Returns(user);
            _tweetRepository.AddTweet(Arg.Any<Tweet>()).Returns(call => call.Arg<Tweet>());

            // Act
            var result = _sut.CreateTweet(user.Id, dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Hello, world", result.Content);
            Assert.Equal(user.Id, result.UserId);
            _tweetRepository.Received(1).AddTweet(Arg.Is<Tweet>(t => t.Content == "Hello, world"));
        }

        [Fact]
        public void DeleteTweet_WhenTweetExists_DeletesItsLikesBookmarksAndRetweets()
        {
            var tweet = new Tweet(Guid.NewGuid(), "Bye");
            _tweetRepository.GetTweetById(tweet.Id).Returns(tweet);
            _tweetRepository.DeleteTweet(tweet.Id).Returns(true);

            var result = _sut.DeleteTweet(tweet.Id);

            Assert.True(result);
            _likeRepository.Received(1).DeleteLikesByTweetId(tweet.Id);
            _bookmarkRepository.Received(1).DeleteBookmarksByTweetId(tweet.Id);
            _retweetRepository.Received(1).DeleteRetweetsByTweetId(tweet.Id);
        }

        [Fact]
        public void DeleteTweet_WhenTweetDoesNotExist_ReturnsFalseAndDeletesNothing()
        {
            var id = Guid.NewGuid();
            _tweetRepository.GetTweetById(id).Returns((Tweet?)null);

            var result = _sut.DeleteTweet(id);

            Assert.False(result);
            _likeRepository.DidNotReceive().DeleteLikesByTweetId(Arg.Any<Guid>());
        }
    }
}