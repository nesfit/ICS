# C habits that the C# compiler refuses. Run with record.sh.
Output ../gif/compile-errors.gif
Set Shell bash
Set FontSize 32
Set Width 1400
Set Height 720
Set Padding 20
Set Theme "Github"
Set TypingSpeed 55ms
Set Framerate 12

Hide
Type "source setup.sh"
Enter
Sleep 3s
Show
Type "cat -n habits.cs"
Enter
Sleep 4s
Type "dotnet build habits.cs"
Enter
Wait+Screen@40s /CS0165/
Sleep 6s
Screenshot ../gif/compile-errors.png
Sleep 1s
Type "clear; cat -n fixed.cs"
Enter
Sleep 4s
Type "dotnet run fixed.cs"
Enter
Wait+Screen@40s /\n3\s/
Sleep 4s
