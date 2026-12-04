using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApp.Api.Controllers;
using WebApp.DatabaseLibrary.DTOs;

namespace WebApp.UnitTests
{
    public class WebAppControllerTests
    {
        private static ManageController CreateManageController(int? userId = null, string? role = null)
        {
            var claims = new List<Claim>();
            if (userId.HasValue)
                claims.Add(new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString()));
            if (!string.IsNullOrEmpty(role))
                claims.Add(new Claim(ClaimTypes.Role, role));

            var identity = userId.HasValue ? new ClaimsIdentity(claims, "test") : new ClaimsIdentity();

            return new ManageController
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext
                    {
                        User = new ClaimsPrincipal(identity)
                    }
                }
            };
        }

        private static TracksController CreateTracksController(int? userId = null, string? role = null)
        {
            var claims = new List<Claim>();
            if (userId.HasValue)
                claims.Add(new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString()));
            if (!string.IsNullOrEmpty(role))
                claims.Add(new Claim(ClaimTypes.Role, role));

            var identity = userId.HasValue ? new ClaimsIdentity(claims, "test") : new ClaimsIdentity();

            return new TracksController
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext
                    {
                        User = new ClaimsPrincipal(identity)
                    }
                }
            };
        }

        [Fact]
        public async Task GetContextAsync_WithoutUserClaim_ReturnsUnauthorized()
        {
            var controller = CreateManageController();

            var result = await controller.GetContextAsync();

            Assert.IsType<UnauthorizedResult>(result.Result);
        }

        [Fact]
        public async Task CreateArtistAsync_EmptyName_ReturnsBadRequest()
        {
            var controller = CreateManageController(userId: 1, role: "Администратор");

            var result = await controller.CreateArtistAsync(new CreateArtistDTO { Name = "  " });

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task UpdateArtistAsync_WithoutUserClaim_ReturnsUnauthorized()
        {
            var controller = CreateManageController();

            var result = await controller.UpdateArtistAsync(1, new UpdateArtistDTO { Name = "name" });

            Assert.IsType<UnauthorizedResult>(result.Result);
        }

        [Fact]
        public async Task CreateAlbumAsync_WithoutUserClaim_ReturnsUnauthorized()
        {
            var controller = CreateManageController();

            var result = await controller.CreateAlbumAsync(new CreateAlbumDTO { Title = "album" });

            Assert.IsType<UnauthorizedResult>(result.Result);
        }

        [Fact]
        public async Task CreateAlbumAsync_EmptyTitle_ReturnsBadRequest()
        {
            var controller = CreateManageController(userId: 1, role: "Администратор");

            var result = await controller.CreateAlbumAsync(new CreateAlbumDTO { Title = "" });

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateTrackAsync_WithoutUserClaim_ReturnsUnauthorized()
        {
            var controller = CreateManageController();

            var result = await controller.CreateTrackAsync(new CreateTrackDTO { Title = "track", Lyrics = "lyrics" });

            Assert.IsType<UnauthorizedResult>(result.Result);
        }

        [Theory]
        [InlineData("", "qwerty")]
        [InlineData("name", "   ")]
        public async Task CreateTrackAsync_EmptyTitleOrLyrics_ReturnsBadRequest(string title, string lyrics)
        {
            var controller = CreateManageController(userId: 1, role: "Администратор");

            var result = await controller.CreateTrackAsync(new CreateTrackDTO { Title = title, Lyrics = lyrics });

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateAnnotationAsync_Unauthenticated_ReturnsUnauthorized()
        {
            var controller = CreateTracksController();

            var result = await controller.CreateAnnotationAsync(1, new CreateAnnotationDTO { Content = "content" });

            Assert.IsType<UnauthorizedResult>(result.Result);
        }

        [Fact]
        public async Task CreateAnnotationAsync_EmptyContent_ReturnsBadRequest()
        {
            var controller = CreateTracksController(userId: 1, role: "Пользователь");

            var result = await controller.CreateAnnotationAsync(1, new CreateAnnotationDTO { Content = "   " });

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task VerifyAnnotationAsync_Unauthenticated_ReturnsUnauthorized()
        {
            var controller = CreateTracksController();

            var result = await controller.VerifyAnnotationAsync(1);

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public async Task VerifyTrackLyricsAsync_Unauthenticated_ReturnsUnauthorized()
        {
            var controller = CreateTracksController();

            var result = await controller.VerifyTrackLyricsAsync(1);

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public async Task ToggleAnnotationLikeAsync_Unauthenticated_ReturnsUnauthorized()
        {
            var controller = CreateTracksController();

            var result = await controller.ToggleAnnotationLikeAsync(1);

            Assert.IsType<UnauthorizedResult>(result.Result);
        }

        [Fact]
        public async Task AddCommentAsync_Unauthenticated_ReturnsUnauthorized()
        {
            var controller = CreateTracksController();

            var result = await controller.AddCommentAsync(1, new CreateCommentDTO { Content = "content" });

            Assert.IsType<UnauthorizedResult>(result.Result);
        }

        [Fact]
        public async Task AddCommentAsync_EmptyContent_ReturnsBadRequest()
        {
            var controller = CreateTracksController(userId: 1, role: "Пользователь");

            var result = await controller.AddCommentAsync(1, new CreateCommentDTO { Content = "" });

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }
    }
}
