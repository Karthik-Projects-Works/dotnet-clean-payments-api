using Moq;
using PaymentLedger.Application.DTOs;
using PaymentLedger.Application.Services;
using PaymentLedger.Domain.Entities;
using PaymentLedger.Domain.Interfaces;

namespace PaymentLedger.UnitTests;

public class PaymentServiceTests
{
    private readonly Mock<IAccountRepository> _accountsMock = new();
    private readonly Mock<ITransactionRepository> _transactionsMock = new();
    private readonly PaymentService _sut;

    public PaymentServiceTests()
    {
        _sut = new PaymentService(_accountsMock.Object, _transactionsMock.Object);
    }

    [Fact]
    public async Task TransferAsync_ShouldSucceed_WhenFundsAreSufficient()
    {
        var src = new Account { Id = Guid.NewGuid(), OwnerName = "Alice", Currency = "USD", Balance = 500m };
        var dst = new Account { Id = Guid.NewGuid(), OwnerName = "Bob", Currency = "USD", Balance = 100m };

        _accountsMock.Setup(r => r.GetByIdAsync(src.Id, It.IsAny<CancellationToken>())).ReturnsAsync(src);
        _accountsMock.Setup(r => r.GetByIdAsync(dst.Id, It.IsAny<CancellationToken>())).ReturnsAsync(dst);

        var result = await _sut.TransferAsync(new TransferRequest(src.Id, dst.Id, 150m, "INV-101"));

        Assert.True(result.Success);
        Assert.NotNull(result.TransactionId);
        Assert.Equal(350m, src.Balance);
        Assert.Equal(250m, dst.Balance);
        _transactionsMock.Verify(t => t.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task TransferAsync_ShouldFail_WhenInsufficientFunds()
    {
        var src = new Account { Id = Guid.NewGuid(), Currency = "USD", Balance = 50m };
        var dst = new Account { Id = Guid.NewGuid(), Currency = "USD", Balance = 100m };

        _accountsMock.Setup(r => r.GetByIdAsync(src.Id, It.IsAny<CancellationToken>())).ReturnsAsync(src);
        _accountsMock.Setup(r => r.GetByIdAsync(dst.Id, It.IsAny<CancellationToken>())).ReturnsAsync(dst);

        var result = await _sut.TransferAsync(new TransferRequest(src.Id, dst.Id, 150m, "INV-102"));

        Assert.False(result.Success);
        Assert.Contains("Insufficient", result.Message);
        _transactionsMock.Verify(t => t.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-25)]
    public async Task TransferAsync_ShouldFail_WhenAmountIsNonPositive(decimal amount)
    {
        var result = await _sut.TransferAsync(new TransferRequest(Guid.NewGuid(), Guid.NewGuid(), amount, "INV-103"));

        Assert.False(result.Success);
    }

    [Fact]
    public async Task TransferAsync_ShouldFail_WhenCurrencyMismatch()
    {
        var src = new Account { Id = Guid.NewGuid(), Currency = "USD", Balance = 500m };
        var dst = new Account { Id = Guid.NewGuid(), Currency = "EUR", Balance = 100m };

        _accountsMock.Setup(r => r.GetByIdAsync(src.Id, It.IsAny<CancellationToken>())).ReturnsAsync(src);
        _accountsMock.Setup(r => r.GetByIdAsync(dst.Id, It.IsAny<CancellationToken>())).ReturnsAsync(dst);

        var result = await _sut.TransferAsync(new TransferRequest(src.Id, dst.Id, 50m, "INV-104"));

        Assert.False(result.Success);
        Assert.Contains("Cross-currency", result.Message);
    }
}
