// Required for 'record' types in Unity (.NET Standard 2.1 compatibility shim)
// record types need IsExternalInit, which doesn't exist in Standard 2.1 — we define it here.
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}