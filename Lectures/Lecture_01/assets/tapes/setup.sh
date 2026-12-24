# Sourced by the tapes: works in a temporary folder and shortens the output of dotnet.
export DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 PS1='> '
tapes=$PWD
folder=$(mktemp -d)
command cp "$tapes/habits.cs" "$folder/habits.cs"
command cp "$tapes/habits-fixed.cs" "$folder/fixed.cs"
cd "$folder" || exit
dotnet() {
  if [ "$1" = build ]; then command dotnet "$@" 2>&1 | grep -oE 'habits\.cs\([0-9,]+\): error.*' | sed 's| An explicit conversion.*||' | sort -u
  elif [ "$1" = new ]; then command dotnet "$@" 2>&1 | grep -E 'created|succeeded'
  else command dotnet "$@"; fi
}
clear
