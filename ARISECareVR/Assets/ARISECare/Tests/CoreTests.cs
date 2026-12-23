using NUnit.Framework;
using UnityEngine;
using ARISECare.Core;
using ARISECare.Backend;

namespace ARISECare.Tests
{
    public class CoreTests
    {
        [Test]
        public void SafetyManager_ComfortBubble_DetectsCloseAvatars()
        {
            GameObject go = new GameObject("SafetyTest");
            var safety = go.AddComponent<SafetyManager>();

            Vector3 userPos = Vector3.zero;
            Vector3 tooClose = new Vector3(0.5f, 0, 0);
            Vector3 safeDist = new Vector3(2.5f, 0, 0);

            Assert.IsTrue(safety.IsWithinComfortBubble(userPos, tooClose));
            Assert.IsFalse(safety.IsWithinComfortBubble(userPos, safeDist));

            Object.DestroyImmediate(go);
        }

        [Test]
        public void SessionTicketValidator_GrantsFacilitatorRole_ForFacilitatorPrefix()
        {
            string facTicket = "fac_session_lead_99";
            bool valid = SessionTicketValidator.ValidateTicket(facTicket, out UserRole role);

            Assert.IsTrue(valid);
            Assert.AreEqual(UserRole.Facilitator, role);
        }

        [Test]
        public void SessionTicketValidator_AssignsStudentRole_ForStudentTicket()
        {
            string studentTicket = "stud_user_123";
            bool valid = SessionTicketValidator.ValidateTicket(studentTicket, out UserRole role);

            Assert.IsTrue(valid);
            Assert.AreEqual(UserRole.Student, role);
        }

        [Test]
        public void SessionTicketValidator_RejectsEmptyTicket()
        {
            bool valid = SessionTicketValidator.ValidateTicket("", out _);
            Assert.IsFalse(valid);
        }
    }
}
