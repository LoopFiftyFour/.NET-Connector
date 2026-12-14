namespace Loop54.User
{
    /// <summary>
    /// The kind of device the end-user is shopping with.
    /// </summary>
    public enum UserDevice
    {
        /// <summary>
        /// The device can't be detected with confidence.
        /// </summary>
        Unknown = 0,
        
        /// <summary>
        /// Shopper uses a desktop device.
        /// </summary>
        Desktop = 1,

        /// <summary>
        /// Shopper uses a mobile device.
        /// </summary>
        Mobile = 2
    }
}
