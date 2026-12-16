using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Tests.Domain
{
    public class TweetTests
    {
        [Fact]
        public void CanBeLiked_WhenTweetContentIsNotNullOrEmpty_ReturnsTrue()
        {
            // Arrange
            var tweet = new Tweet("This is a sample tweet.");
            // Act
            var canBeLiked = tweet.CanBeLiked();
            // Assert
            Assert.True(canBeLiked);
        }



        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void CanBeLiked_WhenContentIsBlank_ReturnsFalse(string content)
        {
            var tweet = new Tweet(content);

            var result = tweet.CanBeLiked();

            Assert.False(result);
        }
    }
}
