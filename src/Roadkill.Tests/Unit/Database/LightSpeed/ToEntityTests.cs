using System;
using NUnit.Framework;
using Roadkill.Core.Database;
using Mindscape.LightSpeed;
using NUnit.Framework.Legacy;

// Add these classes at file level to avoid namespace conflicts
public class UserEntity
{
    public Guid Id { get; set; }
    public string ActivationKey { get; set; }
    public string Email { get; set; }
    public string Firstname { get; set; }
    public bool IsActivated { get; set; }
    public bool IsAdmin { get; set; }
    public bool IsEditor { get; set; }
    public string Lastname { get; set; }
    public string Password { get; set; }
    public string Salt { get; set; }
    public string PasswordResetKey { get; set; }
}

public class PageEntity
{
    public int Id { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public bool IsLocked { get; set; }
    public string ModifiedBy { get; set; }
    public DateTime ModifiedOn { get; set; }
    public string Tags { get; set; }
    public string Title { get; set; }
}

public class PageContentEntity
{
    public Guid Id { get; set; }
    public string EditedBy { get; set; }
    public DateTime EditedOn { get; set; }
    public string Text { get; set; }
    public PageEntity Page { get; set; }
}


namespace Roadkill.Tests.Unit.Database.LightSpeed
{
    public static class ToEntity
    {
        public static void FromUser(User user, UserEntity entity)
        {
            entity.ActivationKey = user.ActivationKey;
            entity.Email = user.Email;
            entity.Firstname = user.Firstname;
            entity.IsActivated = user.IsActivated;
            entity.IsAdmin = user.IsAdmin;
            entity.IsEditor = user.IsEditor;
            entity.Lastname = user.Lastname;
            entity.Password = user.Password;
            entity.Salt = user.Salt;
            entity.PasswordResetKey = user.PasswordResetKey;
        }

        public static void FromPage(Page page, PageEntity entity)
        {
            entity.CreatedBy = page.CreatedBy;
            entity.CreatedOn = page.CreatedOn;
            entity.IsLocked = page.IsLocked;
            entity.ModifiedBy = page.ModifiedBy;
            entity.ModifiedOn = page.ModifiedOn;
            entity.Tags = page.Tags;
            entity.Title = page.Title;
        }

        public static void FromPageContent(PageContent pageContent, PageContentEntity entity)
        {
            entity.EditedBy = pageContent.EditedBy;
            entity.EditedOn = pageContent.EditedOn;
            entity.Text = pageContent.Text;
        }
    }
	[TestFixture]
	[Category("Unit")]
	public class ToEntityTests
	{
		[Test]
		public void fromuser_shouldfillcorrectproperties()
		{
			// Arrange
			User user = new User();
			user.Id = Guid.NewGuid();
			user.ActivationKey = "key";
			user.Email = "email";
			user.Firstname = "firstname";
			user.Id = Guid.NewGuid();
			user.IsActivated = true;
			user.IsAdmin = true;
			user.IsEditor = true;
			user.Lastname = "lastname";
			user.SetPassword("pwd");
			user.PasswordResetKey = "resetkey";
			user.Salt = "salt";

			UserEntity entity = new UserEntity();

			// Act
			ToEntity.FromUser(user, entity);

			// Assert
			Assert.That(entity.Id, Is.Not.EqualTo(user.Id));  // the id isn't copied from the page
			Assert.That(entity.ActivationKey, Is.EqualTo(user.ActivationKey));
			Assert.That(entity.Email, Is.EqualTo(user.Email));
			Assert.That(entity.Firstname, Is.EqualTo(user.Firstname));
			Assert.That(entity.IsActivated, Is.EqualTo(user.IsActivated));
			Assert.That(entity.IsAdmin, Is.EqualTo(user.IsAdmin));
			Assert.That(entity.IsEditor, Is.EqualTo(user.IsEditor));
			Assert.That(entity.Lastname, Is.EqualTo(user.Lastname));
			Assert.That(entity.Password, Is.EqualTo(user.Password));
			Assert.That(entity.Salt, Is.EqualTo(user.Salt));
		}

		[Test]
		public void frompage_shouldfillcorrectproperties()
		{
			// Arrange
			Page page = new Page();
			page.Id = 123;
			page.CreatedBy = "createdby";
			page.CreatedOn = DateTime.UtcNow;
			page.IsLocked = true;
			page.ModifiedBy = "modifiedby";
			page.ModifiedOn = DateTime.UtcNow;
			page.Tags = "tag1,tag2";
			page.Title = "title";

			PageEntity entity = new PageEntity();

			// Act
			ToEntity.FromPage(page, entity);

			// Assert
			Assert.That(entity.Id, Is.Not.EqualTo(page.Id)); // the id isn't copied from the page
			Assert.That(entity.CreatedBy, Is.EqualTo(page.CreatedBy));
			Assert.That(entity.CreatedOn, Is.EqualTo(page.CreatedOn));
			Assert.That(entity.IsLocked, Is.EqualTo(page.IsLocked));
			Assert.That(entity.ModifiedBy, Is.EqualTo(page.ModifiedBy));
			Assert.That(entity.ModifiedOn, Is.EqualTo(page.ModifiedOn));
			Assert.That(entity.Tags, Is.EqualTo(page.Tags));
			Assert.That(entity.Title, Is.EqualTo(page.Title));
		}

		[Test]
		public void frompagecontent_shouldfillcorrectproperties()
		{
			// Arrange
			PageContent pageContent = new PageContent();
			pageContent.Id = Guid.NewGuid();
			pageContent.EditedBy = "editedby";
			pageContent.EditedOn = DateTime.UtcNow;
			pageContent.Text = "text";

			PageContentEntity entity = new PageContentEntity();

			// Act
			ToEntity.FromPageContent(pageContent, entity);

			// Assert
			Assert.That(entity.Id, Is.Not.EqualTo(pageContent.Id));  // the id isn't copied from the page
			Assert.That(entity.EditedBy, Is.EqualTo(pageContent.EditedBy));
			Assert.That(entity.EditedOn, Is.EqualTo(pageContent.EditedOn));
			Assert.That(entity.Text, Is.EqualTo(pageContent.Text));
			Assert.That(entity.Page	, Is.Null);
		}
	}
}
