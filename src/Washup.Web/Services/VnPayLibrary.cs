using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Washup.Web.Services
{
    public class VnPayLibrary
    {
        private readonly SortedList<string, string> _requestData = new SortedList<string, string>(new VnPayCompare());
        private readonly SortedList<string, string> _responseData = new SortedList<string, string>(new VnPayCompare());

        public void AddRequestData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                _requestData.Add(key, value);
            }
        }

        public void AddResponseData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                _responseData.Add(key, value);
            }
        }

        public string GetResponseData(string key)
        {
            return _responseData.TryGetValue(key, out var retValue) ? retValue : string.Empty;
        }

        public string CreateRequestUrl(string baseUrl, string vnpHashSecret)
        {
            var data = new StringBuilder();
            foreach (var (key, value) in _requestData)
            {
                if (!string.IsNullOrEmpty(value))
                {
                    data.Append(UrlEncode(key) + "=" + UrlEncode(value) + "&");
                }
            }

            var queryString = data.ToString();
            if (queryString.Length > 0)
            {
                queryString = queryString.Remove(queryString.Length - 1, 1);
            }

            var vnpSecureHash = HmacSha512(vnpHashSecret, queryString);
            return $"{baseUrl}?{queryString}&vnp_SecureHash={vnpSecureHash}";
        }

        public bool ValidateSignature(string inputHash, string secretKey)
        {
            var rspRaw = GetResponseDataRaw();
            var myChecksum = HmacSha512(secretKey, rspRaw);
            if (string.IsNullOrWhiteSpace(inputHash) ||
                inputHash.Length != 128)
                return false;

            try
            {
                return CryptographicOperations.FixedTimeEquals(
                    Convert.FromHexString(myChecksum),
                    Convert.FromHexString(inputHash));
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private string GetResponseDataRaw()
        {
            var data = new StringBuilder();
            if (_responseData.ContainsKey("vnp_SecureHashType"))
            {
                _responseData.Remove("vnp_SecureHashType");
            }
            if (_responseData.ContainsKey("vnp_SecureHash"))
            {
                _responseData.Remove("vnp_SecureHash");
            }

            foreach (var (key, value) in _responseData)
            {
                if (!string.IsNullOrEmpty(value))
                {
                    data.Append(UrlEncode(key) + "=" + UrlEncode(value) + "&");
                }
            }

            if (data.Length > 0)
            {
                data.Remove(data.Length - 1, 1);
            }

            return data.ToString();
        }

        // Chuyển ký tự mã hóa URL (%3a, %2f) thành CHỮ HOA (%3A, %2F) để khớp 100% với Java Server của VNPay
        private static string UrlEncode(string str)
        {
            if (string.IsNullOrEmpty(str)) return string.Empty;
            var encoded = WebUtility.UrlEncode(str);
            return Regex.Replace(encoded, "(%[0-9a-f]{2})", c => c.Value.ToUpper());
        }

        private static string HmacSha512(string key, string inputData)
        {
            var hash = new StringBuilder();
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var inputBytes = Encoding.UTF8.GetBytes(inputData);
            using (var hmac = new HMACSHA512(keyBytes))
            {
                var hashValue = hmac.ComputeHash(inputBytes);
                foreach (var theByte in hashValue)
                {
                    hash.Append(theByte.ToString("x2"));
                }
            }
            return hash.ToString();
        }
    }

    public class VnPayCompare : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            if (x == y) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            var vnpCompare = CultureInfo.InvariantCulture.CompareInfo;
            return vnpCompare.Compare(x, y, CompareOptions.Ordinal);
        }
    }
}
