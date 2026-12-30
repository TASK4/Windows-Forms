using System.Security.Cryptography;

namespace QuanLyBanHang.Helpers
{
    /// <summary>Băm mật khẩu bằng PBKDF2-SHA256. Chuỗi lưu: soVongLap.salt.hash</summary>
    public static class MatKhauHelper
    {
        private const int SoVongLap = 100_000;

        public static string Bam(string matKhau)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(matKhau, salt, SoVongLap, HashAlgorithmName.SHA256, 32);
            return $"{SoVongLap}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        public static bool KiemTra(string matKhau, string daLuu)
        {
            var phan = (daLuu ?? string.Empty).Split('.');
            if (phan.Length != 3 || !int.TryParse(phan[0], out int vong) || vong <= 0) return false;
            try
            {
                byte[] salt = Convert.FromBase64String(phan[1]);
                byte[] hash = Convert.FromBase64String(phan[2]);
                byte[] thu = Rfc2898DeriveBytes.Pbkdf2(matKhau ?? string.Empty, salt, vong, HashAlgorithmName.SHA256, hash.Length);
                return CryptographicOperations.FixedTimeEquals(thu, hash);
            }
            catch (FormatException) { return false; }
        }
    }
}
