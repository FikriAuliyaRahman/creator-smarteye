using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public class CryptoHandler : MonoBehaviour
{
    private string key = "SMARTEYEPLATFORM";
    public static CryptoHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public string Encrypt(string text) {
        using (var md5 = new MD5CryptoServiceProvider()) {
            using (var tdes = new TripleDESCryptoServiceProvider()) {
                tdes.Key = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
                tdes.Mode = CipherMode.ECB;
                tdes.Padding = PaddingMode.PKCS7;

                using (var transform = tdes.CreateEncryptor()) {
                    byte[] textBytes = UTF8Encoding.UTF8.GetBytes(text);
                    byte[] bytes = transform.TransformFinalBlock(textBytes, 0, textBytes.Length);
                    return Convert.ToBase64String(bytes, 0, bytes.Length);
                }
            }
        }
    }

    public string Decrypt(string cipher) {
        using (var md5 = new MD5CryptoServiceProvider()) {
            using (var tdes = new TripleDESCryptoServiceProvider()) {
                tdes.Key = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
                tdes.Mode = CipherMode.ECB;
                tdes.Padding = PaddingMode.PKCS7;

                using (var transform = tdes.CreateDecryptor()) {
                    byte[] cipherBytes = null;
                    try {
                        cipherBytes = Convert.FromBase64String(cipher);
                    }
                    catch {
                        return null;
                    }
                    byte[] bytes = transform.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                    return UTF8Encoding.UTF8.GetString(bytes);
                }
            }
        }
    }
}
