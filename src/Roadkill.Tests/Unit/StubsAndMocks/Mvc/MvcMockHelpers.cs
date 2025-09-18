using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Moq;
using Roadkill.Core.Mvc;
using Roadkill.Core.Mvc.Setup;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Primitives;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc.Routing;


namespace Roadkill.Tests.Unit.StubsAndMocks.Mvc
{
	/// <summary>
	/// Based on http://www.hanselman.com/blog/ASPNETMVCSessionAtMix08TDDAndMvcMockHelpers.aspx
	/// </summary>
	public static class MvcMockHelpers
	{
		public static HttpContext FakeHttpContext(MvcMockContainer container)
		{
			var context = new Mock<HttpContext>();
			var request = new Mock<HttpRequest>();
			var response = new Mock<HttpResponse>();
			var session = new Mock<ISession>();
			var serviceProvider = new Mock<IServiceProvider>();

			// Request setup
			request.Setup(r => r.Method).Returns("POST");
			request.Setup(r => r.Headers).Returns(new HeaderDictionary());
			request.Setup(r => r.Form).Returns(new FormCollection(new Dictionary<string, StringValues>()));
			request.Setup(r => r.Query).Returns(new QueryCollection(new Dictionary<string, StringValues>()));

			// Response setup
			response.SetupProperty(r => r.StatusCode);

			// Service provider setup
			var hostEnvironment = new Mock<IWebHostEnvironment>();
			hostEnvironment.Setup(h => h.ContentRootPath).Returns(AppDomain.CurrentDomain.BaseDirectory);

			serviceProvider.Setup(s => s.GetService(typeof(IWebHostEnvironment)))
				.Returns(hostEnvironment.Object);
			context.Setup(c => c.RequestServices).Returns(serviceProvider.Object);

			// Context setup
			context.Setup(ctx => ctx.Request).Returns(request.Object);
			context.Setup(ctx => ctx.Response).Returns(response.Object);
			context.Setup(ctx => ctx.Session).Returns(session.Object);

			container.Context = context;
			container.Request = request;
			container.Response = response;
			container.SessionState = session;

			return context.Object;
		}

		public static HttpContext FakeHttpContext(string url)
		{
			MvcMockContainer container = new MvcMockContainer();
			HttpContext context = FakeHttpContext(container);
			context.Request.SetupRequestUrl(url);
			return context;
		}

		public static MvcMockContainer SetFakeControllerContext(this Controller controller, string url = "")
		{
			MvcMockContainer container = new MvcMockContainer();
			HttpContext httpContext = FakeHttpContext(container);

			if (!string.IsNullOrEmpty(url))
				httpContext.Request.SetupRequestUrl(url);

			// Create route data directly for testing
			var routeData = new RouteData();
			routeData.Values["controller"] = "wiki";
			routeData.Values["action"] = "index";

			var actionContext = new ActionContext(httpContext, routeData, new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor());
			controller.ControllerContext = new ControllerContext(actionContext);
			controller.Url = new UrlHelper(actionContext);

			return container;
		}

		static string GetUrlFileName(string url)
		{
			if (url.Contains("?"))
				return url.Substring(0, url.IndexOf("?"));
			else
				return url;
		}

		static NameValueCollection GetQueryStringParameters(string url)
		{
			if (url.Contains("?"))
			{
				NameValueCollection parameters = new NameValueCollection();

				string[] parts = url.Split("?".ToCharArray());
				string[] keys = parts[1].Split("&".ToCharArray());

				foreach (string key in keys)
				{
					string[] part = key.Split("=".ToCharArray());
					parameters.Add(part[0], part[1]);
				}

				return parameters;
			}
			else
			{
				return null;
			}
		}

		public static void SetHttpMethodResult(this HttpRequest request, string httpMethod)
		{
			Mock.Get(request)
				.Setup(req => req.Method)
				.Returns(httpMethod);
		}

		public static void SetupRequestUrl(this HttpRequest request, string url)
		{
			if (url == null)
				throw new ArgumentNullException("url");

			if (!url.StartsWith("~/"))
				throw new ArgumentException("Sorry, we expect a virtual url starting with \"~/\".");

			var mock = Mock.Get(request);
			var queryParams = GetQueryStringParameters(url);
			if (queryParams != null)
			{
				var queryDict = new Dictionary<string, StringValues>();
				foreach (string key in queryParams.AllKeys)
				{
					queryDict.Add(key, new StringValues(queryParams[key]));
				}
				mock.Setup(req => req.Query).Returns(new QueryCollection(queryDict));
			}

			mock.Setup(req => req.Path).Returns(new PathString(GetUrlFileName(url).Replace("~", "")));
			mock.Setup(req => req.PathBase).Returns(new PathString("/"));
		}
	}
}
