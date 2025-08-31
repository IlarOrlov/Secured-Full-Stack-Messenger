using Xunit;
using BusinessLogic.Services;

namespace BusinessLogic.Tests
{
    public class CryptoServiceTests
    {
        private readonly CryptoService cryptoService;

        public CryptoServiceTests()
        {
            cryptoService = new CryptoService("super-secret-key");
        }

        [Fact]
        public void EncryptDecrypt_ReturnsOriginalText()
        {
            string original = "Hello, world!";
            string encrypted = cryptoService.Encrypt(original);
            string decrypted = cryptoService.Decrypt(encrypted);

            Assert.Equal(original, decrypted);
        }

        [Fact]
        public void RsaEncryptDecrypt_ReturnsOriginalText()
        {
            var keys = cryptoService.GenerateRsaKeyPair();
            string message = "Secure Message";

            string encrypted = cryptoService.RsaEncrypt(message, keys.publicKey);
            string decrypted = cryptoService.RsaDecrypt(encrypted, keys.privateKey);

            Assert.Equal(message, decrypted);
        }
    }
}