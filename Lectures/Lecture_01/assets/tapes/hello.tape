# A new console application from the template. Run with record.sh.
Output ../gif/hello.gif
Set Shell bash
Set FontSize 32
Set Width 1400
Set Height 520
Set Padding 20
Set Theme "Github"
Set TypingSpeed 55ms
Set Framerate 12

Hide
Type "source setup.sh"
Enter
Sleep 3s
Show
Type "dotnet new console -o Hello"
Enter
Wait+Screen@40s /succeeded/
Sleep 2s
Type "cd Hello; cat Program.cs"
Enter
Sleep 3s
Type "dotnet run"
Enter
Wait+Screen@40s /\nHello, World!\s/
Sleep 3s
Type "ls bin/Debug/net11.0"
Enter
Sleep 3s
Screenshot ../gif/hello.png
Sleep 1s
