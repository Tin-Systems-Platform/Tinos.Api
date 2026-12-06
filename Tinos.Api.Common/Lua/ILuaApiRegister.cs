namespace Tinos.Api.Common.Lua
{
    /// <summary>
    /// Represents a class that registers Lua functions for use in the Tinos API.
    /// </summary>
    /// <remarks>
    /// This interface is used to define the contract for registering Lua functions in the Tinos API.
    /// </remarks>
    public interface ILuaApiRegister
    {
        /// <summary>
        /// Registers the Lua functions for the Tinos API.
        /// This method is responsible for integrating the C# functions into the Lua scripting environment, allowing Lua scripts to call these functions.
        /// Use <see cref="RegisterLuaFunc"/> to register individual Lua functions.
        /// </summary>
        public void Register();
    }
}