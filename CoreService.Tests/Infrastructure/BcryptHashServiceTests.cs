using CoreService.Infrastructure.Services;
using FluentAssertions;

namespace CoreService.Tests.Infrastructure;

public class BcryptHashServiceTests
{
    private readonly BcryptHashService _hashService;

    public BcryptHashServiceTests()
    {
        _hashService = new BcryptHashService();
    }

    [Fact(DisplayName = "Hash_ShouldGenerateValidHash_GivenPassword")]
    public void Hash_ShouldGenerateValidHash_GivenPassword()
    {
        var senha = "admin123";
        var hash = _hashService.Hash(senha);

        hash.Should().NotBeNullOrWhiteSpace();
        hash.Should().Contain("$2a$");
    }

    [Fact(DisplayName = "Verify_ShouldReturnTrue_GivenCorrectPasswordAndHash")]
    public void Verify_ShouldReturnTrue_GivenCorrectPasswordAndHash()
    {
        var senha = "admin123";
        var hash = _hashService.Hash(senha);
        var isValid = _hashService.Verify(senha, hash);

        isValid.Should().BeTrue();
    }

    [Fact(DisplayName = "Verify_ShouldReturnFalse_GivenIncorrectPassword")]
    public void Verify_ShouldReturnFalse_GivenIncorrectPassword()
    {
        var hash = _hashService.Hash("senhaCorreta");
        var isValid = _hashService.Verify("senhaErrada", hash);

        isValid.Should().BeFalse();
    }
}