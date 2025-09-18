using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.SystemWebAdapters;

namespace Roadkill.Tests.Unit.StubsAndMocks.Mvc
{
    // Create our own base class since we're mocking
    public abstract class HttpCachePolicyBase
    {
        public abstract void SetCacheability(HttpCacheability cacheability);
        public abstract void SetExpires(DateTime date);
        public abstract void SetMaxAge(TimeSpan delta);
        public abstract void SetLastModified(DateTime date);
    }

    // HttpCacheability enum from System.Web
    public enum HttpCacheability
    {
        NoCache = 1,
        Private = 2,
        Server = 3,
        ServerAndNoCache = 3,
        Public = 4,
        ServerAndPrivate = 5
    }

	public class HttpCachePolicyMock : HttpCachePolicyBase
	{
	public new HttpCacheability HttpCacheability { get; set; }
		public DateTime Expires { get; set; }
		public TimeSpan MaxAge { get; set; }
		public DateTime LastModified { get; set; }

		public override void SetCacheability(HttpCacheability cacheability)
		{
			HttpCacheability = cacheability;
		}

		public override void SetExpires(DateTime date)
		{
			Expires = date;
		}

		public override void SetMaxAge(TimeSpan delta)
		{
			MaxAge = delta;
		}

		public override void SetLastModified(DateTime date)
		{
			LastModified = date;
		}

	}
}
