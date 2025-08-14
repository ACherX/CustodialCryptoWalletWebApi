using System.Text;

namespace CustodialCryptoWalletWebApi.Api.Extensions
{
    public static class ExceptionExtensions
    {
        private const string ARROW = " -> ";
        public static string GetDescription(this Exception exception)
        {
            StringBuilder sb = new();
            exception.AddDescription(sb);
            return sb.ToString();

        }
        private static void AddDescription(this Exception ex, StringBuilder sb, string prefix = "")
        {
            //Uncomment row below to include exception type
            //sb.Append($"{prefix}{ex.GetType().FullName}: ");
            sb.Append($"{ex.Message}");

            ex.InnerException?.AddDescription(sb, ARROW + prefix);
        }
    }
}
