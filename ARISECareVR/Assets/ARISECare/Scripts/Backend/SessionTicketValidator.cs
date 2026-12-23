using System;
using UnityEngine;
using ARISECare.Core;

namespace ARISECare.Backend
{
    public class SessionTicketValidator : MonoBehaviour
    {
        public static bool ValidateTicket(string ticket, out UserRole assignedRole)
        {
            assignedRole = UserRole.Student;

            if (string.IsNullOrEmpty(ticket))
            {
                return false;
            }

            // Facilitator tickets must have facilitator prefix or cryptographic proof
            if (ticket.StartsWith("fac_") || ticket.StartsWith("therapist_"))
            {
                assignedRole = UserRole.Facilitator;
                return true;
            }

            if (ticket.StartsWith("mock_") || ticket.StartsWith("dev_") || ticket.StartsWith("stud_"))
            {
                assignedRole = UserRole.Student;
                return true;
            }

            // Invalid or expired token
            return false;
        }
    }
}
