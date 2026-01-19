using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Security.Permissions;

namespace CustomImpersonate
{
    /// <summary>
    /// Personal class to impersonate a given user
    /// </summary>
    public class Impersonate
    {
        /// <summary>
        /// Security level enumeration
        /// </summary>
        enum SECURITY_IMPERSONATION_LEVEL : int
        {
            SecurityAnonymous = 0,
            SecurityIdentification = 1,
            SecurityImpersonation = 2,
            SecurityDelegation = 3
        }

        private int _ErrorCode;

        /// <summary>
        /// Stores returned error code for further use
        /// </summary>
        [Description("Stores returned error code")]
        [Category("Custom")]
        [DefaultValue(0)]
        public int ErrorCode
        {
            get { return _ErrorCode; }
            set { _ErrorCode = value; }
        }

        /// <summary>
        /// Obtains user token
        /// </summary>
        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool LogonUser(string pszUsername, string pszDomain, string pszPassword,
            int dwLogonType, int dwLogonProvider, ref IntPtr phToken);

        /// <summary>
        /// Closes open handes returned by LogonUser
        /// </summary>
        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        public extern static bool CloseHandle(IntPtr handle);

        /// <summary>
        /// Creates duplicate token handle
        /// </summary>
        [DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public extern static bool DuplicateToken(IntPtr ExistingTokenHandle, int SECURITY_IMPERSONATION_LEVEL, ref IntPtr DuplicateTokenHandle);

        /// <summary>
        /// Constructor for the class
        /// </summary>
        public Impersonate()
        {
        }

        /// <summary>
        /// Attempts to impersonate a user.
        /// If successful, returns a WindowsImpersonationContext of the new users identity.
        /// </summary>
        /// <param name="sUsername">Username you want to impersonate</param>
        /// <param name="sDomain">Logon domain</param>
        /// <param name="sPassword">User's password to logon with</param>
        /// <returns></returns>
        public WindowsImpersonationContext ImpersonateUser(string sUsername, string sDomain, string sPassword)
        {
            // Initialize tokens
            IntPtr pExistingTokenHandle = new IntPtr(0);
            IntPtr pDuplicateTokenHandle = new IntPtr(0);

            pExistingTokenHandle = IntPtr.Zero;
            pDuplicateTokenHandle = IntPtr.Zero;

            // If domain name was blank, assume local machine
            if (sDomain == "")
                sDomain = System.Environment.MachineName;

            try
            {
                const int LOGON32_PROVIDER_DEFAULT = 0;
                const int LOGON32_LOGON_INTERACTIVE = 2;

                // Get handle to token
                bool bImpersonated = LogonUser(sUsername, sDomain, sPassword, LOGON32_LOGON_INTERACTIVE, LOGON32_PROVIDER_DEFAULT, ref pExistingTokenHandle);

                // Did LogonUser fail?
                if (false == bImpersonated)
                    ErrorCode = Marshal.GetLastWin32Error();

                bool bRetVal = DuplicateToken(pExistingTokenHandle, (int)SECURITY_IMPERSONATION_LEVEL.SecurityImpersonation, ref pDuplicateTokenHandle);

                // Did DuplicateToken fail?
                if (false == bRetVal)
                {
                    ErrorCode = Marshal.GetLastWin32Error();
                    CloseHandle(pExistingTokenHandle);
                    return null;
                }
                else
                {
                    // Create new identity using new primary token
                    WindowsIdentity newId = new WindowsIdentity(pDuplicateTokenHandle);
                    WindowsImpersonationContext impersonatedUser = newId.Impersonate();

                    return impersonatedUser;
                }
            }

            catch (Exception ex)
            {
                throw ex;
            }

            finally
            {
                // Close handles
                if (pExistingTokenHandle != IntPtr.Zero)
                    CloseHandle(pExistingTokenHandle);

                if (pDuplicateTokenHandle != IntPtr.Zero)
                    CloseHandle(pDuplicateTokenHandle);
            }
        }

    }
}
