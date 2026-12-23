const http = require('http');

const PORT = process.env.PORT || 3001;

// Mock database
const mockSessions = {
  'demo_session_01': {
    id: 'demo_session_01',
    title: 'Mindful Stress Management & Peer Connection',
    facilitatorName: 'Dr. Elena Vance',
    scheduledTime: new Date().toISOString(),
    participantsCount: 2,
    maxParticipants: 8,
    consentRequired: true
  }
};

const server = http.createServer((req, res) => {
  // CORS
  res.setHeader('Access-Control-Allow-Origin', '*');
  res.setHeader('Access-Control-Allow-Methods', 'GET, POST, OPTIONS');
  res.setHeader('Access-Control-Allow-Headers', 'Content-Type, Authorization');

  if (req.method === 'OPTIONS') {
    res.writeHead(204);
    res.end();
    return;
  }

  const url = new URL(req.url, `http://localhost:${PORT}`);

  // 1. Session Access Verification
  if (url.pathname.endsWith('/access') && req.method === 'GET') {
    const parts = url.pathname.split('/');
    const sessionId = parts[parts.length - 2];
    const authHeader = req.headers['authorization'] || '';

    const isFacilitator = authHeader.includes('fac_') || authHeader.includes('therapist');

    res.writeHead(200, { 'Content-Type': 'application/json' });
    res.end(JSON.stringify({
      success: true,
      sessionId: sessionId,
      userRole: isFacilitator ? 'Facilitator' : 'Student',
      displayName: isFacilitator ? 'Dr. Elena (Lead Facilitator)' : 'Student Participant',
      joinTicket: isFacilitator ? `fac_ticket_${Date.now()}` : `stud_ticket_${Date.now()}`,
      consentGranted: true,
      roomDetails: mockSessions[sessionId] || {
        id: sessionId,
        title: 'ARISE Care Wellbeing Sanctuary',
        maxParticipants: 8
      }
    }));
    return;
  }

  // 2. Submit Mood Reflection
  if (url.pathname.endsWith('/mood') && req.method === 'POST') {
    let body = '';
    req.on('data', chunk => body += chunk);
    req.on('end', () => {
      try {
        const payload = JSON.parse(body);
        console.log(`[BackendMock] Recorded Mood Reflection:`, payload);
        res.writeHead(200, { 'Content-Type': 'application/json' });
        res.end(JSON.stringify({ success: true, message: 'Reflection recorded privately.' }));
      } catch (e) {
        res.writeHead(400, { 'Content-Type': 'application/json' });
        res.end(JSON.stringify({ success: false, error: 'Malformed JSON' }));
      }
    });
    return;
  }

  // 3. Health Check
  if (url.pathname === '/api/health') {
    res.writeHead(200, { 'Content-Type': 'application/json' });
    res.end(JSON.stringify({ status: 'ok', mockService: true, time: new Date() }));
    return;
  }

  res.writeHead(404, { 'Content-Type': 'application/json' });
  res.end(JSON.stringify({ error: 'Endpoint not found' }));
});

server.listen(PORT, () => {
  console.log(`ARISE Care Mock Backend running on http://localhost:${PORT}`);
});
