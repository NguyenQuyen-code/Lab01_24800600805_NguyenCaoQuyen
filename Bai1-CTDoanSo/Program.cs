using System.Runtime.InteropServices.Marshalling;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Chương Trình Đoán Số ===");
Random random = new Random();
int targetNumber = random.Next(100, 1000);
String targetString = targetNumber.ToString();
int attempt = 1, MAX_GUESS = 7;
string guess, feedback = "";
while (feedback != "+++" && attempt <= MAX_GUESS)
{
    Console.WriteLine($"Lần đoán thứ: {attempt}");
    guess = Console.ReadLine();
    if(guess==null||guess.Length !=3|| !int.TryParse(guess,out int soDoan)||soDoan<100||soDoan>999)
    {
        Console.WriteLine("=> Vui lòng nhập lại số đúng 3 chữ số (100-999)");
        continue;
    }
    feedback = GetFeedBack(targetString, guess);
    Console.WriteLine($"Phản hồi từ máy tính {feedback}");
    attempt++;
}
if (feedback == "+++")
    Console.WriteLine($"Người chơi đã đoán đúng! Kết thúc trò chơi sau {attempt - 1} lần đoán");
else
    Console.WriteLine($"Người chơi đã thua. Số cần đoán là {targetNumber}");
Console.WriteLine("Nhấn phím bất kì để thoát");
static string GetFeedBack(String target,String guess)
{
    string feedback = "";
    for(int i = 0; i < target.Length; i++)
    {
        if (target[i] == guess[i])
            feedback += "+";
        else if (target.Contains(guess[i].ToString()))
            feedback += "?";
    }
    return feedback;
}
    

