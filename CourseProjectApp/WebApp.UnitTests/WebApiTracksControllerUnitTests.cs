using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using WebApp.Api.Controllers;
using WebApp.DatabaseLibrary.DTOs;

namespace WebApp.UnitTests
{
    public class WebApiTracksControllerUnitTests
    {
        private static TracksController CreateController(int? userId = null, string? role = null)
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
        public async Task CreateAnnotationAsync_Unauthenticated_ReturnsUnauthorized()
        {
            var controller = CreateController();

            var result = await controller.CreateAnnotationAsync(1, new CreateAnnotationDTO { Content = "content" });

            Assert.IsType<UnauthorizedResult>(result.Result);
        }

        [Fact]
        public async Task CreateAnnotationAsync_EmptyContent_ReturnsBadRequest()
        {
            var controller = CreateController(userId: 1, role: "Пользователь");

            var result = await controller.CreateAnnotationAsync(1, new CreateAnnotationDTO { Content = "   " });

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task VerifyAnnotationAsync_Unauthenticated_ReturnsUnauthorized()
        {
            var controller = CreateController();

            var result = await controller.VerifyAnnotationAsync(1);

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public async Task VerifyTrackLyricsAsync_Unauthenticated_ReturnsUnauthorized()
        {
            var controller = CreateController();

            var result = await controller.VerifyTrackLyricsAsync(1);

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public async Task ToggleAnnotationLikeAsync_Unauthenticated_ReturnsUnauthorized()
        {
            var controller = CreateController();

            var result = await controller.ToggleAnnotationLikeAsync(1);

            Assert.IsType<UnauthorizedResult>(result.Result);
        }

        [Fact]
        public async Task AddCommentAsync_Unauthenticated_ReturnsUnauthorized()
        {
            var controller = CreateController();

            var result = await controller.AddCommentAsync(1, new CreateCommentDTO { Content = "content" });

            Assert.IsType<UnauthorizedResult>(result.Result);
        }

        [Fact]
        public async Task AddCommentAsync_EmptyContent_ReturnsBadRequest()
        {
            var controller = CreateController(userId: 1, role: "Пользователь");

            var result = await controller.AddCommentAsync(1, new CreateCommentDTO { Content = "" });

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }
    }
}
