using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApp.Api.Controllers;
using WebApp.DatabaseLibrary.DTOs;

namespace WebApp.UnitTests
{
    public class WebApiManageControllerUnitTests
    {
        private static ManageController CreateController(int? userId = null, string? role = null)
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

        [Fact]
        public async Task GetContextAsync_WithoutUserClaim_ReturnsUnauthorized()
        {
            var controller = CreateController();

            var result = await controller.GetContextAsync();

            Assert.IsType<UnauthorizedResult>(result.Result);
        }

        [Fact]
        public async Task CreateArtistAsync_EmptyName_ReturnsBadRequest()
        {
            var controller = CreateController(userId: 1, role: "Администратор");

            var result = await controller.CreateArtistAsync(new CreateArtistDTO { Name = "  " });

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task UpdateArtistAsync_WithoutUserClaim_ReturnsUnauthorized()
        {
            var controller = CreateController();

            var result = await controller.UpdateArtistAsync(1, new UpdateArtistDTO { Name = "name" });

            Assert.IsType<UnauthorizedResult>(result.Result);
        }

        [Fact]
        public async Task CreateAlbumAsync_WithoutUserClaim_ReturnsUnauthorized()
        {
            var controller = CreateController();

            var result = await controller.CreateAlbumAsync(new CreateAlbumDTO { Title = "album" });

            Assert.IsType<UnauthorizedResult>(result.Result);
        }

        [Fact]
        public async Task CreateAlbumAsync_EmptyTitle_ReturnsBadRequest()
        {
            var controller = CreateController(userId: 1, role: "Администратор");

            var result = await controller.CreateAlbumAsync(new CreateAlbumDTO { Title = "" });

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateTrackAsync_WithoutUserClaim_ReturnsUnauthorized()
        {
            var controller = CreateController();

            var result = await controller.CreateTrackAsync(new CreateTrackDTO { Title = "track", Lyrics = "lyrics" });

            Assert.IsType<UnauthorizedResult>(result.Result);
        }

        [Theory]
        [InlineData("", "qwerty")]
        [InlineData("name", "   ")]
        public async Task CreateTrackAsync_EmptyTitleOrLyrics_ReturnsBadRequest(string title, string lyrics)
        {
            var controller = CreateController(userId: 1, role: "Администратор");

            var result = await controller.CreateTrackAsync(new CreateTrackDTO { Title = title, Lyrics = lyrics });

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }
    }
}
