namespace Muggle.TsExtensions.CodingHelper.Generators {

    /// <summary>
    /// Used to generate a simple user interface for plugin.
    /// </summary>
    /// <remarks>Should be applied on plugin data class.</remarks>
    [System.AttributeUsage(System.AttributeTargets.Class)]
    public class UserInterfaceAttribute : System.Attribute {

        /// <summary>
        /// The type of user interface to be generated.
        /// </summary>
        public UserInterfaceTypes UiType { get; set; }

        /// <summary>
        /// Only used when <see cref="UiType"/> is <see cref="UserInterfaceTypes.WPF"/>.
        /// </summary>
        public string ViewModelQualifiedName { get; set; }

        /// <summary>
        /// Register to generate a user interface.
        /// </summary>
        /// <param name="uiType"><inheritdoc cref="UiType" path="/summary/node()"/></param>
        public UserInterfaceAttribute(UserInterfaceTypes uiType) {
            UiType = uiType;
        }
    }
}