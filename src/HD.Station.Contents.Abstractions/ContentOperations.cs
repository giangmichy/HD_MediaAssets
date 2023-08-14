using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents {
    public static class ContentOperations { 
        public static ContentOperationAuthorizationRequirement Create => new ContentOperationAuthorizationRequirement { Name = nameof(Create) };
        public static ContentOperationAuthorizationRequirement Update => new ContentOperationAuthorizationRequirement { Name = "UpdateContent" };
        public static ContentOperationAuthorizationRequirement Delete => new ContentOperationAuthorizationRequirement { Name = "DeleteContent" };
        public static ContentOperationAuthorizationRequirement Read => new ContentOperationAuthorizationRequirement { Name = "ReadContent" };
        public static ContentOperationAuthorizationRequirement List => new ContentOperationAuthorizationRequirement { Name = "ListContent" };
        public static ContentOperationAuthorizationRequirement ApprovalAsset => new ContentOperationAuthorizationRequirement { Name = "ApprovalAsset" };
        public static ContentOperationAuthorizationRequirement AdminDelete => new ContentOperationAuthorizationRequirement { Name = nameof(AdminDelete) };
        public static ContentOperationAuthorizationRequirement AdminUpdate => new ContentOperationAuthorizationRequirement { Name = nameof(AdminUpdate) };
        public static ContentOperationAuthorizationRequirement Archiving => new ContentOperationAuthorizationRequirement { Name = nameof(Archiving) };
        public static ContentOperationAuthorizationRequirement Download => new ContentOperationAuthorizationRequirement { Name = nameof(Download) };
    }
}
