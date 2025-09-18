using NUnit.Framework;
using Roadkill.Core.Database;
using NUnit.Framework.Legacy;


namespace Roadkill.Tests.Unit.Database
{
	public class RepositoryInfoTests
	{
		[Test]
		public void should_set_properties()
		{
			// Arrange
			var info = new RepositoryInfo("SqlDB", "A Sql Server Mongo Redis Document Store");

			// Act + Assert
			Assert.That(info.Id, Is.EqualTo("SqlDB"));
			Assert.That(info.Description, Is.EqualTo("A Sql Server Mongo Redis Document Store"));
		}

		[Test]
		public void id_should_compare_with_string_and_be_case_insensitive()
		{
			// Arrange
			var info = new RepositoryInfo("SqlDB", "A Sql Server Mongo Redis Document Store");

			// Act + Assert
			ClassicAssert.True(info == "sqldb");
			ClassicAssert.True("sqldb" == info);

			ClassicAssert.True(info != "foo");
			ClassicAssert.True("foo" != info);
		}

		[Test]
		public void id_should_return_false_when_compared_with_null_and_empty_strings()
		{
			// Arrange
			var info = new RepositoryInfo("", "");
			RepositoryInfo nullInfo = null;

			// Act + Assert
			ClassicAssert.True(nullInfo == null);

			ClassicAssert.False(info == null);
			ClassicAssert.False(null == info);
			ClassicAssert.False(info == "");
			ClassicAssert.False("" == info);

			ClassicAssert.True(info != null);
			ClassicAssert.True(null != info);
			ClassicAssert.True(info != "");
			ClassicAssert.True("" != info);
		}

		[Test]
		public void equals_should_be_case_insensitive()
		{
			// Arrange
			var info = new RepositoryInfo("SqlDB", "A Sql Server Mongo Redis Document Store");

			// Act + Assert
			ClassicAssert.True(info.Equals(new RepositoryInfo("sqldb", "notused")));
		}
	}
}
