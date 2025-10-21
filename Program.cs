#nullable enable
using System;

class Program
{
    /// <summary>
    /// 主程式：讀取使用者輸入，僅累加偶數；輸入 "end" 結束。
    /// 結束後依「總和的絕對值」輸出由 '*' 組成的菱形圖案。
    /// </summary>
    static void Main()
    {
        int sum = 0;  // 只累加偶數（含 0、負偶數）

        Console.WriteLine("請輸入數字（僅計算偶數，輸入 end 結束）：");

        while (true)
        {
            string? input = Console.ReadLine();
            if (input == null) break;                 // EOF/輸入中斷保護
            input = input.Trim();                     // 忽略前後空白

            // 輸入 end（大小寫不拘）則離開迴圈
            if (input.Equals("end", StringComparison.OrdinalIgnoreCase))
                break;

            // 嘗試解析成整數
            if (int.TryParse(input, out int number))
            {
                if (number % 2 == 0)                 // 僅計入偶數（含 0、負偶數）
                {
                    // 若擔心極大值溢位，可改用 long 或 checked 區塊
                    sum += number;
                    Console.WriteLine($"加入 {number}，目前總和 = {sum}");
                }
                else
                {
                    Console.WriteLine("⚠️ 輸入的是奇數，未加入總和（僅接受偶數或 0）。");
                }
            }
            else
            {
                Console.WriteLine("輸入錯誤，請重新輸入數字或輸入 end 結束。");
            }
        }

        Console.WriteLine($"總和 = {sum}");

        // ====== 追加功能：依總和的絕對值輸出 '*' 菱形 ======
        int layers = Math.Abs(sum);                   // 層數必須是非負值，取絕對值
        Console.WriteLine();
        Console.WriteLine($"以 |總和| = {layers} 作為菱形層數：");

        if (layers == 0)
        {
            // 總和為 0：輸出最小表示（單顆 *）
            Console.WriteLine("*");
        }
        else
        {
            PrintDiamond(layers);
        }
    }

    /// <summary>
    /// 以給定層數輸出由 '*' 組成的菱形。
    /// 定義：上半部從 1 星開始，每層遞增 2 星；下半部對稱遞減。
    /// 例：layers = 3 會印出共 2*layers-1 = 5 行。
    /// </summary>
    /// <param name="layers">上半部層數（正整數）。</param>
    static void PrintDiamond(int layers)
    {
        // 上半部（含最寬那一層）
        for (int i = 1; i <= layers; i++)
        {
            int spaces = layers - i;      // 左側前置空白數，讓星號置中
            int stars = 2 * i - 1;       // 本層星號數（奇數）
            Console.WriteLine(new string(' ', spaces) + new string('*', stars));
        }

        // 下半部（不重複最寬層，因此從 layers-1 開始）
        for (int i = layers - 1; i >= 1; i--)
        {
            int spaces = layers - i;
            int stars = 2 * i - 1;
            Console.WriteLine(new string(' ', spaces) + new string('*', stars));
        }
    }
}
