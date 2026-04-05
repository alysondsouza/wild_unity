// Suppress nullable warnings globally for the Core assembly.
// Wild.Core was written with <Nullable>enable</Nullable> in .NET 10.
// Unity uses .NET Standard 2.1 which doesn't fully support the nullable context.
#pragma warning disable CS8632