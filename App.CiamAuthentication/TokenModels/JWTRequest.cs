using System;
using System.Collections.Generic;

namespace App.CiamAuthentication.TokenModels
{
    /// <summary>
    /// The header typically consists of two parts: the type of the token, and the signing algorithm
    /// </summary>
    internal sealed class JWTHeader
    {
        /// <summary>
        /// signing algorithm 
        /// </summary>
        ///<example>ES256</example>
        public string alg { get; set; }

        /// <summary>
        /// type of the token
        /// </summary>
        /// <example>JWT</example>
        public string typ { get; set; }
    }

    /// <summary>
    /// It contains the claims. Claims are statements about an entity (typically, the user) and additional data.
    /// </summary>
    internal sealed class JWTPayload
    {
        /// <summary>
        /// URl of CIAM token
        /// </summary>
        /// <example>https://domain_details/virtuallpath/tokenendpoint</example>
        public List<string> aud { get; set; }

        /// <summary>
        /// ClientID : use client_testing_Id from respository
        /// </summary>
        /// <example>16622f95-393c-4645-a7b7-424a383bbdb6</example>
        public Guid iss { get; set; }

        /// <summary>
        /// Token expiration time
        /// </summary>
        /// <example>1638459908</example>
        public long exp { get; set; }

        /// <summary>
        /// ClientID :- use client_testing_Id from respository
        /// </summary>
        /// <example>16622f95-393c-4645-a7b7-424a383bbdb6</example>
        public Guid sub { get; set; }

        /// <summary>
        /// UUID : It's unique Id to generate token at single time for particular request(GuID)
        /// </summary>
        /// <example>887d3fd1-40df-4d34-8c39-a5ce49d1438b</example>
        public Guid jti { get; set; }

        ///// <summary>
        ///// Which System is using
        ///// </summary>
        //public string use { get; set; }

        /// <summary>
        /// Timestamp
        /// </summary>
        public long iat { get; set; }
    }
}