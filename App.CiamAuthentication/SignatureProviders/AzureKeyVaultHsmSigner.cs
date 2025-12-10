/**************************************************************************************
 * Version                      Date                                   Name                                          Description
 * *************************************************************************************
  0.1                          28-02-2023                            Girish Kundar                              Modified:CB-923 :  Accessing Shasl API's Logs added
****************************************************************************************/
using App.CiamAuthentication.Configurations;
using App.CiamAuthentication.Interfaces;
using Azure.Identity;
using Azure.Security.KeyVault.Keys;
using Azure.Security.KeyVault.Keys.Cryptography;
using Microsoft.Extensions.Options;
using Serilog;
using System.Security.Cryptography;

namespace App.CiamAuthentication.SignatureProviders
{
    public class AzureKeyVaultHsmSigner : ISigner
    {
        private readonly string _keyVaultName;
        private readonly string _keyName;

        public AzureKeyVaultHsmSigner(IOptions<AzureKeyVaultHSMConfig> config)
        {
            _keyVaultName = config.Value.KeyVaultName;
            _keyName = config.Value.KeyName;
            Log.Debug("_keyVaultName : " + _keyVaultName);
            Log.Debug("_keyName : " + _keyName);
        }

        /// <summary>
        ///  Sign -  Create signature and sign the payload
        /// </summary>
        /// <param name="bytesToSign"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public byte[] Sign(byte[] bytesToSign)
        {
            try
            {
                Log.Debug("Method Entry : Sign");
                var keyVaultUri = new Uri($"https://{_keyVaultName}.vault.azure.net");
                Log.Debug("keyVaultUri : " + keyVaultUri);
                Log.Debug("Start connecting to Azure Account!");
                var keyClient = new KeyClient(keyVaultUri, new DefaultAzureCredential());
                KeyVaultKey ecKey = keyClient.GetKey(_keyName);
                Log.Debug("ecKey Id : " + ecKey.Id);
                Log.Debug("ecKey Key : " + ecKey.Key);

                Log.Debug($"Connected successfully to azure keyvault: '{_keyVaultName}'");

                var signingAlgorithm = MappAlgorithm(ecKey.Key.CurveName.Value.ToString());
                Log.Debug("signingAlgorithm :" + signingAlgorithm);

                byte[] digest = null;
                using (HashAlgorithm hashAlgo = SHA256.Create())
                {
                    digest = hashAlgo.ComputeHash(bytesToSign);
                }
                var ecCryptoClient = new CryptographyClient(ecKey.Id, new DefaultAzureCredential());
                SignResult ecSignDataResult = ecCryptoClient.Sign(signingAlgorithm, digest);
                Log.Debug($"Payload signed successfully with key '{_keyName}'");
                Log.Debug(" Method Exit Sign method");
                return ecSignDataResult.Signature;
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                Log.Debug($"Signing failed with error: {ex.Message}");
                throw new Exception($"Signing failed with error: {ex.Message}");
            }
        }


        /// <summary>
        ///  MappAlgorithm
        /// </summary>
        /// <param name="algorithmSpec"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        protected SignatureAlgorithm MappAlgorithm(string algorithmSpec)
        {
            Log.Debug(" Inside MappAlgorithm method");
            try
            {
                Dictionary<string, SignatureAlgorithm> mappAlgorithm = new Dictionary<string, SignatureAlgorithm>
                {
                    { "P-256"  , SignatureAlgorithm.ES256 },
                    { "P-384"  , SignatureAlgorithm.ES384 },
                    { "P-521"  , SignatureAlgorithm.ES512 },
                    { "P-256K" , SignatureAlgorithm.ES256K}
                };
                mappAlgorithm.TryGetValue(algorithmSpec, out SignatureAlgorithm selectedAlgorithm);
                Log.Debug(" selectedAlgorithm :" + selectedAlgorithm);
                Log.Debug(" Method Exit MappAlgorithm ");
                return selectedAlgorithm;
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                Log.Debug($"Something is wrong in Mapping SigningAlgorithm: {ex.Message}");
                throw new Exception($"Something is wrong in Mapping SigningAlgorithm: {ex.Message}");
            }
        }
    }
}
