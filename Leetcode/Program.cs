// See https://aka.ms/new-console-template for more information


using System;
using System.Buffers;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Channels;
using static System.Runtime.InteropServices.JavaScript.JSType;


internal class Program
{
    private static async Task Main(string[] args)
    {
        #region LargestNumber
        var nums = new int[] { 10, 2 }; //210
        var nums2 = new int[] { 1, 3, 30, 34, 5, 9 }; //95343301
        //Console.WriteLine(LargestNumber(nums2));
        //https://leetcode.com/problems/largest-number/
        //https://metanit.com/sharp/tutorial/3.23.php
        string LargestNumber(int[] nums)
        {
            if (nums.All(_ => _ == 0)) return "0";

            var s = nums.Select(_ => _.ToString()).ToList();

            s.Sort((a, b) => (b + a).CompareTo(a + b)); // складывает попарно, потом сложенное превращает в одно и продолжает складывать 

            var order = string.Concat(s);

            return order;

        }
        #endregion

        #region Merge Intervalas
        var intervals = new int[][] { [1, 3], [2, 6], [8, 10], [15, 18] }; //[[1,6],[8,10],[15,18]]
        var intervals2 = new int[][] { [1, 4], [4, 5] }; //[[1,5]]
        var intervals3 = new int[][] { [1, 4], [2, 3] }; //[[1,4]]
        //Console.WriteLine(Merge(intervals));
        //https://leetcode.com/problems/merge-intervals/
        int[][] Merge(int[][] intervals)
        {
            var Ordered = intervals.OrderBy(x => x[0]).ToList();

            var subResult = new List<int[]> { Ordered[0] };

            for (int i = 1; i < Ordered.Count(); i++) //(var x in Ordered)
            {
                var Max = subResult.Last()[1];
                var NewStart = Ordered[i][0];
                //var 

                if (Max >= NewStart)
                {
                    if (Ordered[i][1] > Max)
                        subResult.Last()[1] = Ordered[i][1];
                }
                else
                {
                    subResult.Add(Ordered[i]);
                }

            }

            var result = subResult.ToArray();

            return result;
        }
        #endregion

        #region AddTwoNumbers
        var l1 = new ListNode(9, new ListNode(9, new ListNode(9, new ListNode(9, new ListNode(9, new ListNode(9, new ListNode(9)))))));
        var l2 = new ListNode(9, new ListNode(9, new ListNode(9, new ListNode(9)))); //[8,9,9,9,0,0,0,1]

        var l1_2 = new ListNode(2, new ListNode(4, new ListNode(3)));
        var l2_2 = new ListNode(5, new ListNode(6, new ListNode(4))); //807

        //Console.WriteLine(AddTwoNumbers(l1, l2));
        //Console.WriteLine(AddTowNumbersRecursionV1(l1_2, l2_2));
        //Console.WriteLine(AddTowNumbersRecursionV2(l1_2, l2_2));
        //https://leetcode.com/problems/add-two-numbers/description/
        ListNode AddTwoNumbers(ListNode l1, ListNode l2)
        {
            ListNode dummyHead = new ListNode();
            ListNode current = dummyHead;
            int carry = 0;

            while (l1 != null || l2 != null)
            {
                int x = (l1 != null) ? l1.val : 0;
                int y = (l2 != null) ? l2.val : 0;

                int sum = x + y + carry;
                carry = sum / 10;

                current.next = new ListNode(sum % 10);
                current = current.next;

                if (l1 != null)
                    l1 = l1.next;

                if (l2 != null)
                    l2 = l2.next;
            }

            if (carry > 0)
            {
                current.next = new ListNode(carry);
            }

            return dummyHead.next;
        }

        ListNode AddTowNumbersRecursionV1(ListNode l1, ListNode l2)
        {
            var result = AddTowNumbersMainFuncRecursionV1(l1, l2, 0, new ListNode());

            return result;
        }
        ListNode AddTowNumbersRecursionV2(ListNode l1, ListNode l2)
        {
            var result = AddTowNumbersMainFuncRecursionV2(l1, l2, 0);

            return result;
        }

        ListNode AddTowNumbersMainFuncRecursionV1(ListNode l1, ListNode l2, int toAdd, ListNode tree)
        {
            var x = l1 == null ? 0 : l1.val;
            var y = l2 == null ? 0 : l2.val;

            var sum = toAdd == 0 ? x + y : x + y + toAdd;

            toAdd = sum / 10;

            tree.val = sum % 10;


            if (l1?.next != null || l2?.next != null)
            {
                tree.next = new ListNode();
                AddTowNumbersMainFuncRecursionV1(
                        l1.next == null ? new ListNode() : l1.next,
                        l2.next == null ? new ListNode() : l2.next,
                        toAdd, tree.next);
            }
            else if (l1?.next == null && l2?.next == null && toAdd > 0)
            {
                tree.next = new ListNode(toAdd);
            }

            return tree;
        }
        ListNode AddTowNumbersMainFuncRecursionV2(ListNode l1, ListNode l2, int toAdd)
        {
            if (l1 == null && l2 == null && toAdd == 0) return null;

            int total = (l1 != null ? l1.val : 0) + (l2 != null ? l2.val : 0) + toAdd;
            toAdd = total / 10;
            return new ListNode(total % 10, AddTowNumbersMainFuncRecursionV2(l1?.next, l2?.next, toAdd));
        }
        #endregion

        #region СчитаемСтринги/DummyCalculator
        //Считаем Стринги
        //Console.WriteLine(DummyCalculator("1*4*3+1+9+2*2*5"));
        int DummyCalculator(string input)
        {

            var value = Convert.ToInt32(new DataTable().Compute(input, null));


            //List<string> subs = input.Split('+').OrderByDescending(x => x.Length).ToList();

            //subs.Aggregate((Int32.Parse(p), Int32.Parse(x)x) => p *= x);

            //var result = 0;
            //foreach (var sub in subs)
            //{
            //    var subresult = 0;

            //    if (sub.Length > 1)
            //    {
            //        subresult++;

            //        var subslplit= sub.Split("*");

            //        foreach (var item in subslplit)
            //        {
            //            subresult *= Int32.Parse(item);
            //        }
            //    }
            //    else
            //    {
            //        result += Int32.Parse(sub);
            //    }

            //    result += subresult;

            //}

            return value;
        }
        #endregion

        #region TwoSum
        //https://leetcode.com/problems/two-sum/description/
        //Follow-up: Can you come up with an algorithm that is less than O(n2) time complexity? +
        var arr1 = new int[] { 2, 7, 11, 15 };
        var target1 = 9;//[0,1]

        var arr2 = new int[] { 3, 2, 4 };
        var target2 = 6;//[1,2]

        var arr3 = new int[] { 3, 3 };
        var target3 = 6; //[0,1]

        var arr4 = new int[] { 3, 2, 3 };
        var target4 = 6; //[0,1]

        // Console.WriteLine(TwoSum(arr4,target4));
        int[] TwoSum(int[] nums, int target)
        {
            Dictionary<int, int> hasMap = new Dictionary<int, int>();

            for (int i = 0; i < nums.Length; i++)
            {
                int tmp = nums[i];

                if (hasMap.ContainsKey(target - tmp))
                {
                    return new int[] { i, hasMap[target - nums[i]] };
                }

                hasMap[nums[i]] = i;
            }
            return new int[0];
        }
        #endregion

        #region 3 Longest Substring Without Repeating Characters
        //https://leetcode.com/problems/longest-substring-without-repeating-characters/description/
        var s1 = "abcabcbb";//3
        var s2 = "bbbbb";//1
        var s3 = "pwwkew";//3

        var s4 = " ";//1
        var s5 = "";//0
        var s6 = "au";//2
        var s7 = "aab";//2
        var s8 = "ohomm"; //3
        var s9 = "ckilbkd"; //5
        var s10 = "abcazcbb"; //4
        var s11 = "abababba";

        //Console.WriteLine(LengthOfLongestSubstring(s5));

        int LengthOfLongestSubstring(string s)
        {
            var charArr = s.ToCharArray();

            Dictionary<char, int> seen = new Dictionary<char, int>();

            var FirstPointer = 0;

            var MaxLength = 0;

            for (int o = 0; o < charArr.Length; o++)
            {
                var val = charArr[o];
                var num = o;

                if (!seen.TryAdd(charArr[o], o))
                {
                    if ((o - FirstPointer) > MaxLength)
                        MaxLength = (o - FirstPointer);

                    var curPosValue = seen.GetValueOrDefault(charArr[o]);

                    if (curPosValue >= FirstPointer)
                        FirstPointer = curPosValue + 1;

                    seen[charArr[o]] = o;
                }

                //LastPointer++;
            }


            if (charArr.Length - FirstPointer > MaxLength)
                MaxLength = (charArr.Length - FirstPointer);

            return MaxLength;
        }

        #endregion

        #region 5. Longest Palindromic Substring
        //https://leetcode.com/problems/longest-palindromic-substring/

        s1 = "babad";
        s2 = "cbbd";
        s3 = "tenet";
        s4 = "довод";
        s5 = "ac";
        s6 = "abb";
        s7 = "abbbabbbba";

        // Console.WriteLine(LongestPalindrome(s2));

        string LongestPalindrome(string s)
        {
            // Step 1: Preprocess the input string
            StringBuilder processedStr = new StringBuilder("^#");
            foreach (char c in s)
            {
                processedStr.Append(c).Append("#");
            }
            processedStr.Append("$");
            string modifiedString = processedStr.ToString();

            // Step 2: Initialize variables for the algorithm
            int strLength = modifiedString.Length;
            int[] palindromeLengths = new int[strLength];
            int center = 0;  // Current center of the palindrome
            int rightEdge = 0;  // Rightmost edge of the palindrome

            // Step 3: Loop through the modified string to find palindromes
            for (int i = 1; i < strLength - 1; i++)
            {
                palindromeLengths[i] = (rightEdge > i) ?
                    Math.Min(rightEdge - i, palindromeLengths[2 * center - i]) :
                    0;

                // Expand the palindrome around the current character
                var aval = i + 1 + palindromeLengths[i];
                var a = modifiedString[i + 1 + palindromeLengths[i]];


                var bval = i - 1 - palindromeLengths[i];
                var b = modifiedString[i - 1 - palindromeLengths[i]];


                while (modifiedString[i + 1 + palindromeLengths[i]] == modifiedString[i - 1 - palindromeLengths[i]])
                {
                    palindromeLengths[i]++;
                }

                var aa = i + palindromeLengths[i];

                // Update the rightmost edge and center if necessary
                if (i + palindromeLengths[i] > rightEdge)
                {
                    center = i;
                    rightEdge = i + palindromeLengths[i];
                }
            }

            // Step 4: Find the longest palindrome and its center
            int maxLength = 0;
            int maxCenter = 0;
            for (int i = 0; i < strLength; i++)
            {
                if (palindromeLengths[i] > maxLength)
                {
                    maxLength = palindromeLengths[i];
                    maxCenter = i;
                }
            }

            // Step 5: Extract the longest palindrome from the modified string
            int start = (maxCenter - maxLength) / 2;
            int end = start + maxLength;

            // Return the longest palindrome in the original string
            return s.Substring(start, end - start);
        }

        #endregion

        #region Задача с ревю от сбера
        /*using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

public class UserService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<UserService> _logger;
    
    private readonly SqlUserRepository _userRepository;

    public UserService(HttpClient httpClient, ILogger<UserService> logger, SqlUserRepository userRepository)
    {
        _httpClient = httpClient;
        _logger = logger;
        _userRepository = userRepository;
    }


    public userDTO TTTT
    {
        User res= GetUserById(12);
    
        var result= new UserDTO(User);   
    }

    public User GetUserById(int userId)
    {
        
        try
        {
            var user = _userRepository.GetUserById(userId);
            
            if (user == null)
                throw new HttpRequestException("Error", null, statusCode:);

            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by id");
            throw;
        }
    }

    public HttpResponseMessage UpdateUser(User user)
    {
        using var content = new StringContent(JsonSerializer.Serialize(user));
        content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
        return _httpClient.PutAsync($"api/users/{user.Id}", content).Result;
    }
}

public class SqlUserRepository 
{
    private readonly DbConnection _database;

    public SqlUserRepository(DbConnection database)
    {
        _database = database;
    }

    public async TAsk<User> GetUserById(int userId)
    {
        const string query = @"
            select 
                *
            from Users
            where Id = @userId
        ";
        // Вернет User
        return await _database.GetSingle<User?, int>(query, userId); 
    }
}


public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
}*/

        char? FindFirstUniqueChar(string input)
        {
            //var result = 'f';

            char[] values = input.ToCharArray();
            Dictionary<char, int> keyValuePairs = new Dictionary<char, int>();

            if (values.Length == 0)
                return null;

            int curpos = 0;
            //int maxpos = 1;

            for (int i = 0; i <= values.Length - 1; i++)
            {
                if (keyValuePairs.ContainsKey(values[i]))
                {
                    keyValuePairs[values[i]]++;
                    continue;
                }

                keyValuePairs.Add(values[i], 1);

            }

            var result = keyValuePairs.Where(x => x.Value == 1).FirstOrDefault();


            //var arr= values.GroupBy(x=>x)
            //    .Select(y=>new {Key=y, Count=y.Count()})
            //    .Where(x=>x.Count==1)
            //    .SelectMany(x=>x.Key)
            //    .FirstOrDefault();

            //char? result= arr.Where(x=>x.Count==1).SelectMany(x=>x.Key).FirstOrDefault();

            //if(arr == '\0')
            //    return null;


            return '1';

        }
        #endregion

        #region Подготовка К OZON

        #region Задача 1
        /*Реализуй метод IsLoginAvailable(string login, IEnumerable<string> existingLogins), 
         * который проверяет, свободен ли логин. Логин считается занятым,
         * если он уже есть в списке без учёта регистра (case-insensitive).

       Требования:
       Если login пустой или null — вернуть false (невалидный).
       Если existingLogins пустой — вернуть true.
       Сравнение — без учёта регистра (например, "Alice" и "alice" — один логин).
       Оцени сложность по времени и памяти.
       Дополнительно (если останется время): как изменится решение, если метод вызывается очень часто (тысячи раз в секунду), а список логинов большой (миллионы)?
       */
        bool IsLoginAvailable(string login, IEnumerable<string> existingLogins)
        {
            if (string.IsNullOrEmpty(login))
                return false;

            if (existingLogins == null)
                return true;

            return !existingLogins.Any(x =>
            string.Equals(x, login, StringComparison.OrdinalIgnoreCase));
        }
        #endregion

        #region Задача 2
        /*В магазине действует акция: при покупке трёх одинаковых товаров один из них(самый дешёвый) достаётся бесплатно. 
         * Напиши метод, который считает итоговую стоимость корзины с учётом акции.
        csharp decimal CalculateTotal(IEnumerable<decimal> prices)
        
        Пример:
        [100, 50, 200] → 350(скидки нет, разных товаров не хватает для акции)
        [100, 100, 100] → 200(три по 100, один бесплатно)
        [100, 50, 100, 100, 100] → 350(четыре по 100: платим за 3 = 300, плюс 50 = 350)
        [10, 20, 30, 40, 50, 60] → 180 ? Нет — подумай, что значит «одинаковые товары». В этой задаче считаем, что «одинаковые» = одинаковая цена.
        Тогда: три самых дешёвых(10, 20, 30) — среди них нет трёх одинаковых.

        Акция применяется к группам одинаковых цен. Для[10, 20, 30, 40, 50, 60] — акция не применяется вообще → сумма 210.

        Уточни у интервьюера, как трактовать «одинаковые», если неясно — это часть задачи.
        Что проверяют: работа с Dictionary / GroupBy, жадный подход, аккуратность с граничными случаями.*/

        decimal CalculateTotal(IEnumerable<decimal> prices)
        {
            if (prices is null)
                return 0m;

            decimal result = 0m;

            var groups = prices.GroupBy(p => p);

            foreach (var group in groups)
            {
                var count = group.Count();
                var paidCount = count - count / 3;   // ceil(2/3 * count)
                result += group.Key * paidCount;
            }

            return result;
        }


        var a = new List<decimal> { 100, 50, 200 };
        var b = new List<decimal> { 100, 100, 100 };
        var c = new List<decimal> { 100, 50, 100, 100, 100 };
        var d = new List<decimal> { 10, 20, 30, 40, 50, 60 };

        //Console.WriteLine(CalculateTotal(a));
        //Console.WriteLine(CalculateTotal(b));
        //Console.WriteLine(CalculateTotal(c));
        //Console.WriteLine(CalculateTotal(d));

        #endregion

        #region Задача 3
        /*Задача 2 (Medium, ~20 минут): «Валидация скобочной последовательности с несколькими типами»
Напиши метод, который проверяет, является ли строка корректной скобочной последовательностью для трёх типов скобок: (), [], {}.

csharp
bool IsValidBrackets(string s)
Примеры:

"()" → true
"()[]{}" → true
"(]" → false
"([{}])" → true
"([)]" → false
"" → true
"(" → false
null → false

Дополнительно: оцени сложность, проговори, как обрабатываешь null и пустую строку.
Что проверяют: Stack<T>, аккуратность с граничными случаями, умение объяснить алгоритм.
         */

        bool IsValidBrackets(string s)
        {


            var stack = new Stack<char>();

            var result = stack.Count == 0;

            if (s == null)
                return false;


            foreach (char ch in s)
            {
                if (ch is '(' or '{' or '[')
                {
                    stack.Push(ch);
                }
                else if (ch is ')' or '}' or ']')
                {
                    if (!stack.TryPop(out var topitem))
                        return false;

                    var IsMatch = (
                        ch == ')' && topitem == '(' ||
                        ch == '}' && topitem == '{' ||
                        ch == ']' && topitem == '['
                        );

                    return IsMatch;
                }

            }

            return stack.Count == 0;
        }

        var a1 = "()";
        var b2 = "()[]{}";
        var c3 = "(]";
        var d4 = "([{}])";
        var e = "([)]";
        var f = "";
        var g = "(";

        IsValidBrackets(a1);
        IsValidBrackets(b2);
        IsValidBrackets(c3);
        IsValidBrackets(d4);
        IsValidBrackets(e);
        IsValidBrackets(f);
        IsValidBrackets(g);
        IsValidBrackets(null);

        #endregion

        #region Задача 4
        /*Задача 3 (Medium-Hard, ~25 минут): «Throttling HTTP-запросов»
Напиши метод, который асинхронно выполняет список HTTP-запросов, но не более N одновременно (например, N = 3). 
        Метод должен вернуть результаты в том же порядке, что и входные запросы.

csharp
Task<string[]> ExecuteWithLimitAsync(
    IEnumerable<string> urls, 
    int maxConcurrency, 
    CancellationToken ct)

Требования:
Не более maxConcurrency запросов одновременно.
Результаты — в порядке urls.
Если один запрос упал — метод не падает, а возвращает для него, например, null или сообщение об ошибке (реши сам, как обрабатывать).
Поддержка CancellationToken.
Что проверяют: SemaphoreSlim, async/await, обработка ошибок, сохранение порядка, работа с CancellationToken.
Подсказка (не обязательна): подумай про SemaphoreSlim + Task.WhenAll + индексы.

*/
        async Task<string?[]> ExecuteWithLimitAsync(
            IEnumerable<string> urls,
            int maxConcurrency,
            CancellationToken ct)
        {
            if (urls is null)
                return Array.Empty<string?>();

            if (maxConcurrency <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxConcurrency));

            var urlList = urls.ToList();                    // один проход
            using var semaphore = new SemaphoreSlim(maxConcurrency, maxConcurrency);

            var tasks = urlList.Select(url => ProcessUrlAsync(semaphore, ct, url)).ToArray();

            return await Task.WhenAll(tasks);
        }

        async Task<string?> ProcessUrlAsync(
            SemaphoreSlim semaphore,
            CancellationToken ct,
            string url)
        {
            await semaphore.WaitAsync(ct);   // токен в WaitAsync!
            try
            {
                // имитация HTTP-запроса
                await Task.Delay(Random.Shared.Next(100, 500), ct);
                return url.ToUpperInvariant();   // результат используется
            }
            catch (OperationCanceledException)
            {
                throw;   // отмену пробрасываем
            }
            catch (Exception)
            {
                return null;   // ошибка запроса — null, метод не падает
            }
            finally
            {
                semaphore.Release();
            }
        }

        var ExecuteWithLimitAsync1 = new string[] { "1", "2", "3", "4", "5" };


        await ExecuteWithLimitAsync(ExecuteWithLimitAsync1, 3, new CancellationToken());

        #endregion

        #region Задача 5 - тестовый варинт протсо запомнить как пишеться
        /*🟢 Уровень 1: Базовый перевод (разминка, 5 минут)
        Задача: реализуй метод TransferAsync(long fromId, long toId, decimal amount, CancellationToken ct).

        Требования:
        Снять amount со счёта fromId, зачислить на toId — атомарно.
        Если на fromId недостаточно денег — откатить и бросить исключение.
        Если amount <= 0 — бросить ArgumentException.

        Что проверяют: базовый BeginTransactionAsync, Commit/Rollback, проверка баланса.

        Level 3: оптимистичная блокировка (без FOR UPDATE)
         */


        /*
         * protected override void OnModelCreating(ModelBuilder modelBuilder) - обязательно указать
        {
        modelBuilder.Entity<User>()
        .Property(u => u.Version)
        .IsRowVersion(); // В Npgsql это автоматически связывает свойство с колонкой xmin [4]
        }
         */

        //    async Task TransferAsync(
        //long fromId, long toId, decimal amount, CancellationToken ct)
        //{
        //    if (fromId == toId) throw new ArgumentException(...);
        //    if (amount <= 0) throw new ArgumentOutOfRangeException(...);

        //    const int maxRetries = 3;

        //    for (int attempt = 0; attempt < maxRetries; attempt++)
        //    {
        //        await using var tx = await context.Database.BeginTransactionAsync(ct);
        //        try
        //        {
        //            var from = await context.Wallets.FirstAsync(w => w.Id == fromId, ct);
        //            var to = await context.Wallets.FirstAsync(w => w.Id == toId, ct);

        //            if (from.Balance < amount)
        //                throw new InsufficientFundsException();

        //            from.Balance -= amount;
        //            to.Balance += amount;

        //            // EF Core сам добавит WHERE version = @old, если Version — concurrency token
        //            await context.SaveChangesAsync(ct);
        //            await tx.CommitAsync(ct);
        //            return;   // успех
        //        }
        //        catch (DbUpdateConcurrencyException) when (attempt < maxRetries - 1)
        //        {
        //            await tx.RollbackAsync(CancellationToken.None);
        //            // перечитываем и пробуем снова
        //        }
        //        catch
        //        {
        //            await tx.RollbackAsync(CancellationToken.None);
        //            throw;
        //        }
        //    }

        //    throw new DbUpdateConcurrencyException("Transfer failed after retries");
        //}

        /*альт вариант 
         * public async Task TransferAsync(
    long fromId, long toId, decimal amount, CancellationToken ct)
{
    // 1. Валидация ДО транзакции
    if (fromId == toId)
        throw new ArgumentException("Cannot transfer to the same account", nameof(toId));
    if (amount <= 0)
        throw new ArgumentOutOfRangeException(nameof(amount));

    // 2. Сортировка ID — единый порядок захвата блокировок
    var firstId  = Math.Min(fromId, toId);
    var secondId = Math.Max(fromId, toId);

    await using var tx = await context.Database.BeginTransactionAsync(ct);
    try
    {
        // 3. FOR UPDATE — пессимистичная блокировка В ПОРЯДКЕ ID
        var first = await context.Wallets
            .FromSqlRaw("SELECT * FROM accounts WHERE id = {0} FOR UPDATE", firstId)
            .FirstAsync(ct);

        var second = await context.Wallets
            .FromSqlRaw("SELECT * FROM accounts WHERE id = {0} FOR UPDATE", secondId)
            .FirstAsync(ct);

        // 4. Определяем источник/получателя
        var source = first.Id == fromId ? first : second;
        var target = first.Id == fromId ? second : first;

        if (source.Balance < amount)
            throw new InsufficientFundsException();

        // 5. Двигаем деньги
        source.Balance -= amount;
        target.Balance += amount;

        // 6. Один SaveChanges — одна транзакция
        await context.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    }
    catch
    {
        await tx.RollbackAsync(CancellationToken.None);
        throw;
    }
}
         */



        #endregion

        #region Задача 6
        /*Контекст: есть сервис, который получает список ID документов и должен для 
         * каждого асинхронно запросить внешний API (например, GET /documents/{id}). 
         * Внешний API нестабилен: может отвечать медленно или падать. 
         * Нужно обработать список с ограничением конкурентности и таймаутом на каждый запрос.
         * 
         * Требования:
            Не более maxConcurrency запросов одновременно.
            На каждый запрос — таймаут perRequestTimeout. Если не успел — результат для этого ID = DocumentResult.Timeout(id).
            Если запрос упал с исключением — результат = DocumentResult.Error(id, message). Метод не падает целиком.
            Если ct отменён — метод бросает OperationCanceledException (отмена — это не ошибка).
            Результаты — в том же порядке, что и documentIds.
            Edge cases: documentIds == null → пустой список; maxConcurrency <= 0 → ArgumentOutOfRangeException; пустой список → пустой результат.
         */

        async Task<IReadOnlyList<DocumentResult>> FetchDocumentsAsync(
     IEnumerable<long> documentIds,
     int maxConcurrency,
     TimeSpan perRequestTimeout,
     CancellationToken ct)
        {
            if (documentIds is null)
                return Array.Empty<DocumentResult>();

            if (maxConcurrency <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxConcurrency));

            var ids = documentIds.ToList();
            if (ids.Count == 0)
                return Array.Empty<DocumentResult>();

            ct.ThrowIfCancellationRequested();

            using var semaphore = new SemaphoreSlim(maxConcurrency, maxConcurrency);
            var tasks = new Task<DocumentResult>[ids.Count];

            for (int i = 0; i < ids.Count; i++)
            {
                var index = i;
                var id = ids[i];
                tasks[index] = ProcessOneAsync(id, semaphore, perRequestTimeout, ct);
            }

            return await Task.WhenAll(tasks);
        }

        static async Task<DocumentResult> ProcessOneAsync(
           long id,
           SemaphoreSlim semaphore,
           TimeSpan timeout,
           CancellationToken ct)
        {
            await semaphore.WaitAsync(ct);   // без таймаута — ждём жетон
            try
            {
                using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                timeoutCts.CancelAfter(timeout);   // таймаут — на запрос

                try
                {
                    var content = await FetchFromApiAsync(id, timeoutCts.Token);
                    return DocumentResult.Success(id, content);
                }
                catch (OperationCanceledException) when (!ct.IsCancellationRequested)
                {
                    return DocumentResult.Timeout(id);   // таймаут, не отмена
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    return DocumentResult.Errors(id, ex.Message);   // ошибка API
                }
            }
            finally
            {
                semaphore.Release();   // ← ВСЕГДА
            }
        }

        static async Task<string> FetchFromApiAsync(long id, CancellationToken ct)
        {
            await Task.Delay(Random.Shared.Next(50, 500), ct); // имитация задержки
            if (id % 10 == 0) throw new HttpRequestException($"API error for {id}");
            return $"content-{id}";
        }


        #endregion

        #region Задача 7

        async Task<int> ProcessDocumentsAsync(
            IAsyncEnumerable<Document> source,
            int workerCount,
            int channelCapacity,
            Func<Document, CancellationToken, Task> processor,
            CancellationToken ct)
        {
            if (source is null) throw new ArgumentNullException(nameof(source));
            if (processor is null) throw new ArgumentNullException(nameof(processor));
            if (workerCount <= 0) throw new ArgumentOutOfRangeException(nameof(workerCount));
            if (channelCapacity <= 0) throw new ArgumentOutOfRangeException(nameof(channelCapacity));

            ct.ThrowIfCancellationRequested();


            var channel = Channel.CreateBounded<Document>(new BoundedChannelOptions(channelCapacity) 
            {
                SingleWriter = true,
                SingleReader = false,
                FullMode=BoundedChannelFullMode.Wait
            });

            var successCount = 0;

            var producerTask = Task.Run(async () =>
            {
                try
                {
                    await foreach(var doc in source.WithCancellation(ct))
                    {
                        await channel.Writer.WriteAsync(doc,ct);
                    }

                }
                finally
                {
                    channel.Writer.Complete();
                }
            },ct);

            var consumerTask = Enumerable.Range(0, workerCount).Select(x => Task.Run(async () =>
            {
                await foreach (var doc in channel.Reader.ReadAllAsync(ct))
                {
                    try
                    {
                        await processor(doc, ct);
                        Interlocked.Increment(ref successCount);
                    }
                    catch (OperationCanceledException) when (ct.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }
            }, ct)).ToArray();

            try
            {
                await Task.WhenAll(consumerTask);
                await producerTask;   // пробросит ошибку source, если была
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;   // отмена — пробрасываем
            }

            return successCount;

        }

        #endregion
        #endregion

        Console.ReadKey();
    }
}

public record Document(long Id, string Content);

public record DocumentResult(long Id, string? Content, string? Error, bool IsTimeout)
{
    public static DocumentResult Success(long id, string content) => new(id, content, null, false);
    public static DocumentResult Timeout(long id) => new(id, null, "Timeout", true);
    public static DocumentResult Errors(long id, string error) => new(id, null, error, false);
}

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
}


//https://leetcode.com/problems/add-two-numbers/description/
public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}
