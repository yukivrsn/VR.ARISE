/**
 * Backend Mock API Test Suite
 */
const http = require('http');

const BASE_URL = 'http://localhost:3001';

function testEndpoint(path, method = 'GET', headers = {}, body = null) {
  return new Promise((resolve, reject) => {
    const url = new URL(path, BASE_URL);
    const req = http.request(url, { method, headers }, (res) => {
      let data = '';
      res.on('data', chunk => data += chunk);
      res.on('end', () => {
        try {
          resolve({ status: res.statusCode, body: JSON.parse(data) });
        } catch {
          resolve({ status: res.statusCode, body: data });
        }
      });
    });
    req.on('error', reject);
    if (body) req.write(JSON.stringify(body));
    req.end();
  });
}

async function runBackendTests() {
  console.log('\n======================================================');
  console.log('--- ARISE CARE BACKEND API VERIFICATION SUITE ---');
  console.log('======================================================\n');

  let passed = 0;
  let total = 0;

  function assert(condition, message) {
    total++;
    if (condition) {
      console.log(`  [PASS] ${message}`);
      passed++;
    } else {
      console.error(`  [FAIL] ${message}`);
    }
  }

  try {
    // 1. Health check
    const health = await testEndpoint('/api/health');
    assert(health.status === 200 && health.body.status === 'ok', 'API health check returns 200 OK');

    // 2. Student Session Access
    const studentAccess = await testEndpoint('/api/sessions/demo_session_01/access');
    assert(studentAccess.status === 200, 'Student session access returns 200');
    assert(studentAccess.body.userRole === 'Student', 'Default role assigned as Student');
    assert(studentAccess.body.joinTicket.startsWith('stud_ticket_'), 'Short-lived student join ticket generated');

    // 3. Facilitator Session Access with Token
    const facAccess = await testEndpoint('/api/sessions/demo_session_01/access', 'GET', {
      'Authorization': 'Bearer fac_verified_lead_token'
    });
    assert(facAccess.body.userRole === 'Facilitator', 'Authorized token grants Facilitator role');
    assert(facAccess.body.joinTicket.startsWith('fac_ticket_'), 'Facilitator ticket issued');

    // 4. Mood reflection submission
    const moodRes = await testEndpoint('/api/sessions/demo_session_01/mood', 'POST', {
      'Content-Type': 'application/json'
    }, {
      sessionId: 'demo_session_01',
      userId: 'usr_maya',
      mood: 'Peaceful',
      note: 'Felt very grounded by the breathing orb.'
    });
    assert(moodRes.status === 200 && moodRes.body.success === true, 'Voluntary mood reflection recorded');

    console.log('\n------------------------------------------------------');
    console.log(`BACKEND RESULTS: ${passed}/${total} assertions passed (${Math.round((passed/total)*100)}%)`);
    console.log('------------------------------------------------------\n');
    process.exit(passed === total ? 0 : 1);
  } catch (err) {
    console.error('Backend test failure:', err);
    process.exit(1);
  }
}

runBackendTests();
