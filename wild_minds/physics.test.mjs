import test from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';

const html = readFileSync(new URL('./index.html', import.meta.url), 'utf8');
const source = html.split('<script>')[1].split('</script>')[0];
function harness(assertions) {
  const element = () => ({ getContext: () => ({}), setAttribute() {}, blur() {}, addEventListener() {} });
  const document = { getElementById: element, addEventListener() {} };
  const window = { addEventListener() {} };
  // Execute the actual browser physics, without drawing or a real browser.
  return new Function('document', 'window', 'requestAnimationFrame', 'assert',
    source + '\n' + assertions)(document, window, () => {}, assert);
}

for (const n of [1, 2]) {
  test('route ' + n + ' can reach the nest without falling', () => {
    const result = harness(`
      reset(); choose(${n});
      const landed = [], routeIdx = ${JSON.stringify(n===1?[0,1,3,4,6,7,9]:[0,2,3,5,6,8,9])};
      let target = 1;
      for (let i=0; i<120*50 && !won && falls===0; i++) {
        keys.clear();
        if (p.ground === routeIdx[target]) { landed.push(p.ground); target++; }
        if (p.ground !== null) {
          keys.add("KeyD");
          const b=platforms[p.ground];
          if (p.ground!==9 && p.x>=b.x+b.w-28) { jump(); keys.add("Space"); }
        } else {
          const b=platforms[routeIdx[target]];
          if (p.x<b.x+b.w*.5-33) keys.add("KeyD");
          if (p.vy>0 && p.x<b.x+18) keys.add("Space");
        }
        tick(step);
      }
      return {won,falls,landed};
    `);
    assert.equal(result.won, true);
    assert.equal(result.falls, 0);
    assert.deepEqual(result.landed, n===1?[1,3,4,6,7,9]:[2,3,5,6,8,9]);
  });
}
test('route and lift are rejected in air and route-specific perches', () => harness(`
  reset(); choose(2); prepare(); assert.equal(p.lift,true);
  jump(); assert.equal(p.vy,-540); assert.equal(p.lift,false);
  choose(1); prepare(); assert.equal(route,2); assert.equal(p.lift,false);
  p.ground=2; choose(1); prepare(); assert.equal(route,2); assert.equal(p.lift,false);
`));
test('fall returns to last common checkpoint and clears prepared lift', () => harness(`
  reset(); checkpoint=3; p.ground=null; p.y=H+100; p.lift=true;
  tick(step); assert.equal(falls,1); assert.equal(p.ground,3);
  assert.equal(p.lift,false); assert.equal(p.energy,1.25); assert.equal(p.vy,0);
`));
test('restart restores deterministic initial state', () => harness(`
  choose(2); checkpoint=6; falls=4; won=true; keys.add("KeyD");
  reset(); assert.equal(route,1); assert.equal(checkpoint,0);
  assert.equal(won,false); assert.equal(falls,0); assert.equal(keys.size,0);
  assert.equal(p.x,75); assert.equal(p.ground,0);
`));
