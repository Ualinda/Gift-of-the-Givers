namespace Unit_testing
{
    using GOTG_ST10361648;
    using GOTG_ST10361648.Models;
    [TestClass]
    public sealed class Test1
    {
       

        [TestMethod]
        public void TestUser()
        {
            User user = new User
            {
                UserID = 1,
                Name = "Test User",
                Email = "test@example.com",
                PasswordHash = "hashedpassword",
                Role = "Admin"
            };

            Assert.IsNotNull(user);
            Assert.AreEqual("Test User", user.Name);
            Assert.AreEqual("test@example.com", user.Email);
            Assert.AreEqual("Admin", user.Role);
        }

        [TestMethod]
        public void TestVolunteer()
        {
            Volunteer volunteer = new Volunteer
            {
                VolunteerID = 1,
                UserID = 1,
                Skills = "First Aid",
                Availability = "Weekends"
            };

            Assert.IsNotNull(volunteer);
            Assert.AreEqual("First Aid", volunteer.Skills);
            Assert.AreEqual("Weekends", volunteer.Availability);
        }

        [TestMethod]
        public void TestDonation()
        {
            Donation donation = new Donation
            {
                DonationID = 1,
                UserID = 1,
                ProjectID = 2,
                Amount = 100.50m,
                Item = "Blankets",
                Date = DateTime.Now
            };

            Assert.IsNotNull(donation);
            Assert.AreEqual("Blankets", donation.Item);
            Assert.AreEqual(100.50m, donation.Amount);
            Assert.AreEqual(1, donation.UserID);
            Assert.AreEqual(2, donation.ProjectID);
        }

        [TestMethod]
        public void TestIncidentReport()
        {
            IncidentReport incident = new IncidentReport
            {
                ReportID = 1,
                UserID = 1,
                Title = "Test Incident",
                Description = "Description of incident",
                Location = "Test Location"
            };

            Assert.IsNotNull(incident);
            Assert.AreEqual("Test Incident", incident.Title);
            Assert.AreEqual("Description of incident", incident.Description);
            Assert.AreEqual("Test Location", incident.Location);
            Assert.AreEqual(1, incident.UserID);
        }

        // Example for Project model
        [TestMethod]
        public void TestProject()
        {
            Project project = new Project
            {
                ProjectID = 1,
                ProjectName = "Test Project",
                Location = "Test Location",
                Status = "Active"
            };

            Assert.IsNotNull(project);
            Assert.AreEqual("Test Project", project.ProjectName);
            Assert.AreEqual("Test Location", project.Location);
            Assert.AreEqual("Active", project.Status);
        }
    }
}
