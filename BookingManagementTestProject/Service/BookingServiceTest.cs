using BookingManagementServiceProject.Common.Helper;
using BookingManagementServiceProject.DTOs.Request;
using BookingManagementServiceProject.Exception;
using BookingManagementServiceProject.Models;
using BookingManagementServiceProject.Repository.IRepository;
using BookingManagementServiceProject.Services;
using BookingManagementServiceProject.Services.IService;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;

namespace BookingManagementTestProject.Service
{
    public class BookingServiceTest
    {
        private readonly Mock<IBookingRepository> _bookingRepositoryMoq;
        private readonly Mock<IAuditLogRepository> _auditLogRepositoryMoq;
        private readonly IBookingService _bookingService;
        public BookingServiceTest()
        {
            _auditLogRepositoryMoq = new Mock<IAuditLogRepository>();
            _bookingRepositoryMoq = new Mock<IBookingRepository>();
            _bookingService = new BookingService(_bookingRepositoryMoq.Object,_auditLogRepositoryMoq.Object);
        }
        #region CreateAsync
        [Fact]
        public async Task CreateAsync_ShouldThrowConflict_WhenBookingOverlaps()
        {
            var request = new BookingRequest
            {
                ResourceId = "resource1",
                UserId = "user1",
                StartDateTime = new DateTime(2026, 7, 4, 9, 0, 0, DateTimeKind.Utc),
                EndDateTime = new DateTime(2026, 7, 4, 11, 0, 0, DateTimeKind.Utc)
            };
            var existingBooking = new Booking
            {
                Id = Guid.NewGuid(),
                ResourceId = "resource1",
                UserId = "user2",
                StartDateTime = new DateTime(2026, 7, 4, 10, 0, 0, DateTimeKind.Utc),
                EndDateTime = new DateTime(2026, 7, 4, 12, 0, 0, DateTimeKind.Utc),
                Status = BookingStatus.Active
            };

            _bookingRepositoryMoq
                .Setup(x => x.GetAsync(It.IsAny<Expression<Func<Booking, bool>>>(), null))
                .ReturnsAsync(existingBooking);

            var action = async () => await _bookingService.CreateAsync(request);

            await action.Should().ThrowAsync<ApiException>().Where(ex => ex.StatusCode == StatusCodes.Status409Conflict);
        }
        [Fact]
        public async Task CreateAsync_ShouldCreateBooking_WhenRequestIsValid()
        {
            var request = new BookingRequest
            {
                ResourceId = "resource1",
                UserId = "user1",
                StartDateTime = new DateTime(2026, 7, 4, 9, 0, 0, DateTimeKind.Utc),
                EndDateTime = new DateTime(2026, 7, 4, 11, 0, 0, DateTimeKind.Utc)
            };

            _bookingRepositoryMoq
                .Setup(b => b.GetAsync(It.IsAny<Expression<Func<Booking, bool>>>(), null))
                .ReturnsAsync((Booking?)null);

            var result = await _bookingService.CreateAsync(request);

            result.Should().NotBeNull();
            result.ResourceId.Should().Be("resource1");
            result.UserId.Should().Be("user1");
            result.Status.Should().Be(BookingStatus.Active);
            _bookingRepositoryMoq.Verify(b => b.CreateAsync(It.IsAny<Booking>()), Times.Once);
        }
        [Fact]
        public async Task CreateAsync_ShouldThrowBadRequest_WhenStartDateIsAfterEndDate()
        {
            var request = new BookingRequest
            {
                ResourceId = "resource1",
                UserId = "user1",
                StartDateTime = new DateTime(2026, 7, 4, 11, 0, 0, DateTimeKind.Utc),
                EndDateTime = new DateTime(2026, 7, 4, 9, 0, 0, DateTimeKind.Utc)
            };

            Func<Task> act = async () => await _bookingService.CreateAsync(request);
            var exception = await act.Should().ThrowAsync<ApiException>();

            exception.Which.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            exception.Which.Message.Should().Be("Start Date Must Be Before End Date");

            _bookingRepositoryMoq.Verify(r => r.CreateAsync(It.IsAny<Booking>()), Times.Never);
        }
        #endregion
        #region CancelBookingAsync
        [Fact]
        public async Task CancelAsync_ShouldReturnTrue_WhenBookingExists()
        {
            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                ResourceId = "resource1",
                UserId = "user1",
                StartDateTime = DateTime.UtcNow,
                EndDateTime = DateTime.UtcNow.AddHours(1),
                Status = BookingStatus.Active
            };

            _bookingRepositoryMoq
                .Setup(r => r.GetAsync(
                    It.IsAny<Expression<Func<Booking, bool>>>(),
                    null))
                .ReturnsAsync(booking);

            var result = await _bookingService.CancelAsync(booking.Id);

            result.Should().BeTrue();

            booking.Status.Should().Be(BookingStatus.Cancelled);
            booking.CancelledAt.Should().NotBeNull();

            _bookingRepositoryMoq.Verify(
                r => r.UpdateAsync(It.IsAny<Booking>()),
                Times.Once);
        }

        [Fact]
        public async Task CancelAsync_ShouldReturnFalse_WhenBookingDoesNotExist()
        {
            _bookingRepositoryMoq
                .Setup(r => r.GetAsync(
                    It.IsAny<Expression<Func<Booking, bool>>>(),
                    null))
                .ReturnsAsync((Booking?)null);

            var result = await _bookingService.CancelAsync(Guid.NewGuid());

            result.Should().BeFalse();

            _bookingRepositoryMoq.Verify(
                r => r.UpdateAsync(It.IsAny<Booking>()),
                Times.Never);
        }

        [Fact]
        public async Task CancelAsync_ShouldReturnFalse_WhenBookingAlreadyCancelled()
        {
            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                ResourceId = "resource1",
                UserId = "user1",
                StartDateTime = DateTime.UtcNow,
                EndDateTime = DateTime.UtcNow.AddHours(1),
                Status = BookingStatus.Cancelled,
                CancelledAt = DateTime.UtcNow
            };

            _bookingRepositoryMoq
                .Setup(r => r.GetAsync(
                    It.IsAny<Expression<Func<Booking, bool>>>(),
                    null))
                .ReturnsAsync(booking);

            var result = await _bookingService.CancelAsync(booking.Id);

            result.Should().BeFalse();

            _bookingRepositoryMoq.Verify(
                r => r.UpdateAsync(It.IsAny<Booking>()),
                Times.Never);
        }
        #endregion
        #region GetByResourceAsync
        [Fact]
        public async Task GetByResourceAsync_ShouldReturnBookings_WhenBookingsExist()
        {
            var bookings = new List<Booking>
            {
                new Booking
                {
                    Id = Guid.NewGuid(),
                    ResourceId = "resource1",
                    UserId = "user1",
                    StartDateTime = new DateTime(2026, 7, 4, 10, 0, 0, DateTimeKind.Utc),
                    EndDateTime = new DateTime(2026, 7, 4, 11, 0, 0, DateTimeKind.Utc),
                    Status = BookingStatus.Active,
                    CreatedAt = DateTime.UtcNow
                }
            };

            _bookingRepositoryMoq
                .Setup(r => r.GetAllAsync(
                    It.IsAny<Expression<Func<Booking, bool>>>(),
                    null))
                .ReturnsAsync(bookings);

            var result = await _bookingService.GetByResourceAsync("resource1", null, null);

            result.Should().HaveCount(1);
            result[0].ResourceId.Should().Be("resource1");
        }

        [Fact]
        public async Task GetByResourceAsync_ShouldThrowNotFound_WhenNoBookingsExist()
        {
            _bookingRepositoryMoq
                .Setup(r => r.GetAllAsync(
                    It.IsAny<Expression<Func<Booking, bool>>>(),
                    null))
                .ReturnsAsync(new List<Booking>());

            Func<Task> act = async () =>
                await _bookingService.GetByResourceAsync("resource1", null, null);

            var exception = await act.Should().ThrowAsync<ApiException>();

            exception.Which.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        }
        #endregion
    }
}
