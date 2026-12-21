using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwitterClone.Application.Interfaces;

namespace TwitterClone.Application.Services
{
    public class UserDataCleanupService : IUserDataCleanupService
    {
        private readonly ITweetRepository _tweetRepository;
        private readonly ITweetService _tweetService;
        private readonly ILikeRepository _likeRepository;
        private readonly IBookmarkRepository _bookmarkRepository;
        private readonly IRetweetRepository _retweetRepository;
        private readonly IFollowRepository _followRepository;
        private readonly IMessageRepository _messageRepository;
        private readonly INotificationRepository _notificationRepository;
        private readonly IUserRepository _userRepository;

        public UserDataCleanupService(
            ITweetRepository tweetRepository,
            ITweetService tweetService,
            ILikeRepository likeRepository,
            IBookmarkRepository bookmarkRepository,
            IRetweetRepository retweetRepository,
            IFollowRepository followRepository,
            IMessageRepository messageRepository,
            INotificationRepository notificationRepository,
            IUserRepository userRepository)
        {
            _tweetRepository = tweetRepository;
            _tweetService = tweetService;
            _likeRepository = likeRepository;
            _bookmarkRepository = bookmarkRepository;
            _retweetRepository = retweetRepository;
            _followRepository = followRepository;
            _messageRepository = messageRepository;
            _notificationRepository = notificationRepository;
            _userRepository = userRepository;
        }

        public bool DeleteUser(Guid userId)
        {
            var user = _userRepository.GetUserById(userId);
            if (user == null)
                return false;

            foreach (var tweet in _tweetRepository.GetTweetsByUserId(userId))
            {
                _tweetService.DeleteTweet(tweet.Id);
            }

            _likeRepository.DeleteLikesByUserId(userId);
            _bookmarkRepository.DeleteBookmarksByUserId(userId);
            _retweetRepository.DeleteRetweetsByUserId(userId);
            _followRepository.DeleteFollowsByUserId(userId);
            _messageRepository.DeleteMessagesByUserId(userId);
            _notificationRepository.DeleteNotificationsByUserId(userId);

            return _userRepository.DeleteUser(user);
        }
    }
}
