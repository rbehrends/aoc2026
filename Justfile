[private]
list:
	just --list

# Build projects for all days
buildall mode="Release":
	dotnet build -c {{mode}} -v quiet

# Clean all projects
clean:
	dotnet clean -c Release -v quiet
	dotnet clean -c Debug -v quiet

# Run the project for the given day with the default input
run day mode="Release":
	dotnet run -c {{mode}} -v quiet --project Day{{day}} input/input{{replace_regex(day, "[^0-9]", "")}}.txt

# Run the project for the given day with the given input
runwith day input mode="Release":
	dotnet run -c {{mode}} -v quiet --project Day{{day}} {{input}}


# Run the project for the given day with the test input
test day mode="Release":
	dotnet run -c {{mode}} -v quiet --project Day{{day}} input/test{{replace_regex(day, "[^0-9]", "")}}.txt

# Build the project for the given day
build day mode="Release":
	dotnet build -c {{mode}} -v quiet --project Day{{day}}

# Build the project for the given day using NativeAOT
native day:
	dotnet publish -c Release -p:PublishAot=true Day{{day}}

