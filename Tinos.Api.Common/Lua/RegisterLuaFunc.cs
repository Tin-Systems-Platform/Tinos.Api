using Cosmos.Executable.Lua;

namespace Tinos.Api.Common.Lua
{
    /// <summary>
    /// Represents a class that registers Lua functions for use in the Tinos API.
    /// </summary>
    /// <remarks>
    /// This class is used to register Lua functions that can be called from the Tinos API.
    /// </remarks>
    public static class RegisterLuaFunc
    {
        /// <summary>
        /// Registers Lua functions to the specified Lua state. 
        /// This method allows for the integration of C# functions into the Lua scripting environment, enabling Lua scripts to call these functions.
        /// </summary>
        public static void Register(ILuaState luaState, CSharpFunctionDelegate luaFunction, string name)
        {
            luaState.PushCSharpFunction(luaFunction);
            luaState.SetGlobal(name);
        }

    }
}