using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Utils
{
    public static class CheckTypeUtil
    {
        public static bool IsPerfectNumber(int n)
        {
            int sum = 0;
            for (int i = 1; i <= n / 2; i++) // chỉ cần duyệt đến n/2
            {
                if (n % i == 0)
                    sum += i;
            }
            return sum == n;
        }

        public static bool IsSquareNumber(int n)
        {
            int root = (int)Math.Sqrt(n);
            return root * root == n;
        }

        public static bool IsPrimeNumber(int n)
        {
            if (n < 2) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;

            int limit = (int)Math.Sqrt(n);
            for (int i = 3; i <= limit; i += 2)
            {
                if (n % i == 0)
                    return false;
            }
            return true;
        }

    }
}
