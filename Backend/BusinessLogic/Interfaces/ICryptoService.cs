namespace BusinessLogic.Interfaces
{
    public interface ICryptoService
    {
        // AES (Symmetric)
        string Encrypt(string plainText);
        string Decrypt(string encryptedText);

        // RSA (Asymmetric)
        string RsaEncrypt(string plainText, string publicKey);
        string RsaDecrypt(string encryptedText, string privateKey);

        // RSA Key Generation
        (string publicKey, string privateKey) GenerateRsaKeyPair();
    }
}