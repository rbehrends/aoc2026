[private]
list:
	just --list

# Build projects for all days
buildall:
	dotnet build -c Release -v quiet

# Clean all projects
clean:
	dotnet clean -c Release -v quiet
	dotnet clean -c Debug -v quiet

# Run the project for the given day with the default input
run day:
	dotnet run -c Release -v quiet --project Day{{day}} input/input{{replace_regex(day, "[^0-9]", "")}}.txt

# Run the project for the given day with the given input
runwith day input:
	dotnet run -c Release -v quiet --project Day{{day}} {{input}}


# Run the project for the given day with the test input
test day:
	dotnet run -c Release -v quiet --project Day{{day}} input/test{{replace_regex(day, "[^0-9]", "")}}.txt

# Build the project for the given day
build day:
	dotnet build -c Release -v quiet --project Day{{day}}

# Build the project for the given day using NativeAOT
native day:
	dotnet publish -c Release -p:PublishAot=true Day{{day}}

