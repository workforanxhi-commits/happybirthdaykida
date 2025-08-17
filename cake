<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8" />
<meta name="viewport" content="width=device-width,initial-scale=1" />
<title>Happy Birthday Kida 🎂</title>
<style>
  :root{
    --bg: #f7f7fb;
    --ink:#1f2330;
    --accent:#ff5a91;
    --plate:#e6e9f0;
    --cake1:#ffb6c1;
    --cake2:#ff9bb0;
    --frost:#fff5fb;
    --choc:#8a4b2a;
    --wick:#2b2b2b;
    --flame:#ffd86b;
    --flame2:#ff9b2f;
    --meter-good:#2ecc71;
    --meter-warn:#f1c40f;
    --meter-bad:#e74c3c;
  }
  html,body{height:100%}
  body{
    margin:0;
    font-family: system-ui, -apple-system, Segoe UI, Roboto, "Helvetica Neue", Arial, "Apple Color Emoji", "Segoe UI Emoji";
    background: radial-gradient(1200px 600px at 50% -10%, #fff, var(--bg));
    color:var(--ink);
    display:flex;
    align-items:center;
    justify-content:center;
    padding:16px;
  }
  .app{
    width:min(940px, 100%);
    display:grid;
    gap:16px;
  }
  header{
    text-align:center;
  }
  header h1{
    margin:0 0 4px;
    font-weight:800;
    letter-spacing:.2px;
  }
  header p{
    margin:0;
    opacity:.8;
  }

  /* Cake area */
  .stage{
    position:relative;
    aspect-ratio: 16 / 10;
    background: linear-gradient(#fff0, #fff0), radial-gradient(120% 100% at 50% 0%, #ffffff80, #ffffff00 65%);
    border-radius:24px;
    box-shadow:
      0 1px 0 rgba(0,0,0,.05) inset,
      0 10px 30px rgba(0,0,0,.07);
    overflow:hidden;
  }

  /* Plate */
  .plate{
    position:absolute;
    bottom:18px; left:50%;
    width:86%;
    height:22%;
    transform:translateX(-50%);
    background: radial-gradient(120% 80% at 50% 20%, #fff, var(--plate) 60%, #cfd4df 85%);
    border-radius:50% / 35%;
    box-shadow: 0 6px 18px rgba(0,0,0,.12) inset;
  }

  /* Cake body */
  .cake{
    position:absolute;
    left:50%; top:34%;
    transform:translateX(-50%);
    width:min(86%, 780px);
    height:46%;
  }
  .cake .body{
    position:absolute; inset:auto 0 0 0; height:78%;
    background:
      radial-gradient(90% 55% at 50% -20%, #ffffffde, #ffffff00 60%),
      linear-gradient(180deg, var(--cake1), var(--cake2));
    border-radius: 18px;
    box-shadow:
      0 -2px 0 #ffffffa0 inset,
      0 12px 24px rgba(0,0,0,.12);
  }
  /* Frosting top ellipse */
  .cake .top{
    position:absolute; left:5%; right:5%; top:-10%;
    height:38%;
    background: radial-gradient(120% 95% at 50% 30%, #fff, #ffe6f1 70%);
    border-radius:50% / 40%;
    border: 3px solid #fff6;
    box-shadow:
      0 8px 0 #ffcadc inset,
      0 10px 16px rgba(0,0,0,.10);
  }
  /* Drips */
  .cake .drips{
    position:absolute; left:0; right:0; top:26%;
    height:22%;
    background:
      radial-gradient(18px 28px at 8% -10%, #fff, #fff0 70%),
      radial-gradient(22px 32px at 32% -10%, #fff, #fff0 70%),
      radial-gradient(20px 28px at 50% -10%, #fff, #fff0 70%),
      radial-gradient(24px 36px at 68% -10%, #fff, #fff0 70%),
      radial-gradient(18px 26px at 86% -10%, #fff, #fff0 70%);
    filter: drop-shadow(0 3px 0 #ffcadc);
  }

  /* "Piped" text on frosting */
  .piping{
    position:absolute; top:-2%; left:8%; right:8%;
    height:36%;
    display:flex; align-items:center; justify-content:center; text-align:center;
    pointer-events:none; user-select:none;
  }
  .piping span{
    font-family: "Brush Script MT", "Snell Roundhand", "Segoe Script", cursive;
    font-size: clamp(20px, 5.2vw, 48px);
    line-height:1.05;
    color:#a01850;
    text-shadow:
      0 2px 0 #fff,
      0 4px 0 #ffd2e2,
      0 0 8px #ffffffb3;
  }

  /* Candles area on top of cake */
  .candles{
    position:absolute; left:8%; right:8%; top:10%;
    height:34%;
    display:block;
    pointer-events:none;
  }

  .candle{
    position:absolute;
    width: clamp(6px, 0.9vw, 10px);
    height: 56%;
    transform-origin: 50% 100%;
    display:flex; align-items:flex-end; justify-content:center;
    filter: drop-shadow(0 2px 3px rgba(0,0,0,.1));
  }
  .candle .wax{
    width:100%;
    height: 86%;
    background:
      repeating-linear-gradient(135deg, #fff8, #fff8 6px, #fff0 6px, #fff0 12px),
      linear-gradient(180deg, #ffd1dc, #ff8fab);
    border-radius: 6px;
    border:1px solid #ffd1dc;
  }
  .candle .wick{
    position:absolute; top:-10px;
    width:2px; height:12px; background:linear-gradient(#111, #444);
    border-radius:2px;
  }
  .candle .flame{
    position:absolute; top:-24px;
    width: clamp(10px, 1.4vw, 16px); height: clamp(16px, 2.2vw, 24px);
    background:
      radial-gradient(60% 60% at 50% 55%, #fffde5, #ffe78f 60%, #ffb12a 75%, #0000 76%),
      radial-gradient(60% 60% at 50% 45%, #fff9c7, #ffda5b 70%, #ff9b2f 85%, #0000 86%);
    border-radius: 50% 50% 50% 50% / 58% 58% 42% 42%;
    filter: drop-shadow(0 0 6px #ffa800) drop-shadow(0 0 16px #ff9a00aa);
    animation: flicker .09s infinite alternate ease-in-out, sway 1.8s infinite ease-in-out;
  }
  @keyframes flicker{
    0%{ transform: translateY(0) scaleX(1) scaleY(1); opacity:.96}
    100%{ transform: translateY(-1px) scaleX(.95) scaleY(1.05); opacity:1 }
  }
  @keyframes sway{
    0%{ transform:translateY(0) rotate(-2deg) }
    50%{ transform:translateY(-1px) rotate(2deg) }
    100%{ transform:translateY(0) rotate(-2deg) }
  }
  .candle .smoke{
    position:absolute; top:-18px;
    width:6px; height:6px; border-radius:50%;
    background: radial-gradient(circle, #bbb 0, #bbb8 40%, #bbb0 70%, #0000 71%);
    opacity:0; transform:translateY(0) scale(.9);
  }
  .candle.out .flame{ opacity:0; transform:translateY(-8px) scaleY(.2); transition:.28s ease-out; animation:none; filter:none }
  .candle.out .smoke{
    animation: smoke 900ms ease-out forwards;
  }
  @keyframes smoke{
    0%{opacity:.7; transform: translateY(0) scale(.9)}
    60%{opacity:.4; transform: translateY(-26px) scale(1.4)}
    100%{opacity:0; transform: translateY(-40px) scale(1.6)}
  }

  /* Controls */
  .controls{
    display:flex; flex-wrap:wrap; gap:10px; align-items:center; justify-content:center;
  }
  button, .toggle{
    appearance:none; border:none; cursor:pointer;
    background: linear-gradient(#fff, #f1f3f7);
    color:var(--ink);
    border-radius:999px;
    padding:10px 16px;
    font-weight:600;
    box-shadow:
      0 1px 0 #fff inset,
      0 1px 2px rgba(0,0,0,.06),
      0 4px 12px rgba(0,0,0,.06);
    transition: transform .05s ease, box-shadow .2s ease;
  }
  button:hover{ transform: translateY(-1px) }
  button:active{ transform: translateY(0) scale(.98) }

  .meter{
    display:flex; align-items:center; gap:10px;
    margin-top:4px; justify-content:center; flex-wrap:wrap;
    font-size:.95rem;
  }
  .bar-wrap{
    width:min(360px, 85vw); height:10px; background:#e9edf3; border-radius:999px; overflow:hidden;
    box-shadow: inset 0 1px 2px #00000010;
  }
  .bar{
    height:100%; width:0%;
    background: linear-gradient(90deg, var(--meter-good), var(--meter-warn), var(--meter-bad));
    transition: width .08s linear;
  }
  .status{
    font-weight:600; opacity:.9;
  }

  /* Confetti canvas overlay */
  canvas#confetti{
    position:fixed; inset:0; pointer-events:none; z-index:50;
  }

  /* Accessibility and reduced motion */
  @media (prefers-reduced-motion: reduce){
    .candle .flame{ animation: none }
  }

  /* Small screens */
  @media (max-width:540px){
    header h1{ font-size: clamp(18px, 6vw, 28px) }
  }

  /* Footer tip */
  .tip{
    text-align:center; font-size:.9rem; opacity:.7;
  }
  .sr-only{ position:absolute; width:1px; height:1px; padding:0; margin:-1px; overflow:hidden; clip:rect(0,0,0,0); white-space:nowrap; border:0 }
</style>
</head>
<body>
  <div class="app" role="application" aria-label="Birthday cake with candles">
    <header>
      <h1>🎂 Happy Birthday, Kida!</h1>
      <p id="instruction">Tap <b>Start &amp; enable mic</b>, then blow toward your mic to blow out the candles.</p>
    </header>

    <div class="stage" id="stage" aria-describedby="instruction">
      <div class="candles" id="candles" aria-label="24 candles on the cake"></div>

      <div class="cake" aria-hidden="true">
        <div class="top"></div>
        <div class="piping"><span>Happy Birthday Kida</span></div>
        <div class="drips"></div>
        <div class="body"></div>
      </div>

      <div class="plate" aria-hidden="true"></div>
    </div>

    <div class="controls" role="group" aria-label="Controls">
      <button id="startBtn">▶️ Start &amp; enable mic</button>
      <button id="fallbackBtn" title="Use this if the mic is blocked">👉 Tap to blow</button>
      <button id="resetBtn">🔁 Reset</button>
      <label class="toggle" title="Toggle song">
        <input type="checkbox" id="muteToggle" style="display:none" />
        <span id="muteLabel">🔊 Song on</span>
      </label>
    </div>

    <div class="meter">
      <div class="bar-wrap" aria-hidden="true"><div class="bar" id="meterBar"></div></div>
      <div class="status" id="status">Idle</div>
    </div>

    <p class="tip">If the microphone is blocked, use <b>Tap to blow</b>. Works best over HTTPS.</p>

    <div class="sr-only" id="live" aria-live="polite"></div>
  </div>

  <canvas id="confetti"></canvas>

<script>
(function(){
  // ====== Candle creation (24) ======
  const TOTAL_CANDLES = 24;
  const candlesEl = document.getElementById('candles');

  function createCandles(){
    candlesEl.innerHTML = '';
    const rows = 2, perRow = TOTAL_CANDLES / rows;
    for(let i=0;i<TOTAL_CANDLES;i++){
      const c = document.createElement('div');
      c.className = 'candle';
      const wax = document.createElement('div'); wax.className='wax';
      const wick = document.createElement('div'); wick.className='wick';
      const flame = document.createElement('div'); flame.className='flame';
      const smoke = document.createElement('div'); smoke.className='smoke';
      c.append(wax, wick, flame, smoke);

      // Position in 2 rows evenly spaced
      const row = Math.floor(i / perRow);
      const col = i % perRow;
      const leftPct = ( (col + 0.5) / perRow) * 100;
      const topPct = row === 0 ? 18 : 36; // slightly staggered
      c.style.left = `calc(${leftPct}% - ${Math.random()*2-1}px)`;
      c.style.top  = `calc(${topPct}% + ${Math.random()*1.5 - 0.75}px)`;
      c.style.transform = `rotate(${(Math.random()*2-1.0).toFixed(2)}deg)`;
      candlesEl.appendChild(c);
    }
  }

  createCandles();

  // ====== Mic + Blow detection ======
  const startBtn = document.getElementById('startBtn');
  const fallbackBtn = document.getElementById('fallbackBtn');
  const resetBtn = document.getElementById('resetBtn');
  const statusEl = document.getElementById('status');
  const meterBar = document.getElementById('meterBar');
  const liveRegion = document.getElementById('live');
  const muteToggle = document.getElementById('muteToggle');
  const muteLabel  = document.getElementById('muteLabel');

  let audioCtx = null, analyser = null, micSource = null, micStream = null, rafId = null;
  let baseline = 0, threshold = 0.18, listening = false, triggered = false, calibrating = false;
  let hotFrames = 0;

  function setStatus(txt){ statusEl.textContent = txt; }

  function setMeter(v){ // v in [0..1]
    const pct = Math.max(0, Math.min(1, v)) * 100;
    meterBar.style.width = `${pct}%`;
  }

  function rmsTimeDomain(bytes){
    // bytes = Uint8Array from getByteTimeDomainData with mean ~128
    let sum=0;
    for(let i=0;i<bytes.length;i++){
      const x = (bytes[i]-128)/128; // normalize [-1..1]
      sum += x*x;
    }
    return Math.sqrt(sum/bytes.length);
  }

  async function startMic(){
    try{
      if(!audioCtx){
        audioCtx = new (window.AudioContext || window.webkitAudioContext)();
      }
      await audioCtx.resume(); // iOS requires in user gesture
      micStream = await navigator.mediaDevices.getUserMedia({
        audio: {
          echoCancellation: false,
          noiseSuppression: false,
          autoGainControl: false,
        }
      });

      micSource = audioCtx.createMediaStreamSource(micStream);
      analyser = audioCtx.createAnalyser();
      analyser.fftSize = 2048;
      analyser.smoothingTimeConstant = 0.2;
      micSource.connect(analyser);

      listening = true;
      calibrating = true;
      setStatus('Calibrating mic…');
      const calSamples = [];
      const buf = new Uint8Array(analyser.fftSize);

      const calStart = performance.now();
      while(performance.now() - calStart < 1400){
        analyser.getByteTimeDomainData(buf);
        calSamples.push(rmsTimeDomain(buf));
        await new Promise(r=>setTimeout(r, 50));
      }
      calSamples.sort((a,b)=>a-b);
      baseline = calSamples[Math.floor(calSamples.length*0.6)] || 0.02; // 60th percentile
      threshold = Math.max(baseline + 0.06, 0.18); // adaptive floor
      calibrating = false;
      setStatus('Listening… blow to extinguish!');
      loopAnalyze();
    }catch(err){
      console.error(err);
      setStatus('Mic unavailable. Use “Tap to blow”.');
      alert('Microphone access was blocked or failed. You can still use "Tap to blow".');
    }
  }

  function stopMic(){
    listening = false;
    if(rafId) cancelAnimationFrame(rafId);
    if(micStream){
      micStream.getTracks().forEach(t=>t.stop());
      micStream = null;
    }
    if(micSource){ try{ micSource.disconnect(); }catch(_){ } micSource=null; }
    if(analyser){ try{ analyser.disconnect(); }catch(_){ } analyser=null; }
  }

  function loopAnalyze(){
    if(!listening || !analyser) return;
    const buf = new Uint8Array(analyser.fftSize);
    analyser.getByteTimeDomainData(buf);
    const level = rmsTimeDomain(buf); // 0..~0.7
    setMeter(Math.min(level * 1.8, 1));

    // Basic debounce: need consecutive "hot" frames
    if(level > threshold) hotFrames++;
    else hotFrames = Math.max(0, hotFrames-2);

    // "Blow" detected if above threshold for ~250ms (approx)
    if(hotFrames > 12 && !triggered){
      onBlow();
      return; // we stop mic afterwards
    }
    rafId = requestAnimationFrame(loopAnalyze);
  }

  function extinguishCandles(){
    document.querySelectorAll('.candle').forEach((c,i)=>{
      // Small random delay for realism
      setTimeout(()=> c.classList.add('out'), Math.random()*180);
    });
  }

  function relightCandles(){
    triggered = false;
    document.querySelectorAll('.candle').forEach(c=>c.classList.remove('out'));
    stopConfetti();
    stopSong();
    setMeter(0);
    setStatus('Idle');
  }

  function announce(msg){
    liveRegion.textContent = '';
    setTimeout(()=> liveRegion.textContent = msg, 50);
  }

  async function onBlow(){
    triggered = true;
    stopMic(); // save battery/cpu
    extinguishCandles();
    startConfetti();
    if(!muteToggle.checked){ playHappyBirthday(); }
    setStatus('Candles out! 🎉');
    announce('Candles out. Happy Birthday!');
  }

  // ====== Confetti ======
  const confettiCanvas = document.getElementById('confetti');
  const ctx = confettiCanvas.getContext('2d');
  let confettiRAF = null, confettiParts = [], confettiRunning = false, confettiEndTime = 0;

  function resizeCanvas(){
    confettiCanvas.width = window.innerWidth;
    confettiCanvas.height = window.innerHeight;
  }
  window.addEventListener('resize', resizeCanvas, {passive:true});
  resizeCanvas();

  function startConfetti(){
    confettiRunning = true;
    confettiParts = [];
    const reduce = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const count = reduce ? 60 : 220;
    const colors = ['#ff7aa2','#ffd166','#06d6a0','#4cc9f0','#bdb2ff','#f77f00'];
    for(let i=0;i<count;i++){
      confettiParts.push({
        x: Math.random()*confettiCanvas.width,
        y: -20 - Math.random()*confettiCanvas.height*0.4,
        w: 6 + Math.random()*6,
        h: 10 + Math.random()*12,
        cx: Math.random()*1 + .5,
        cy: 2 + Math.random()*2.8,
        rot: Math.random()*Math.PI*2,
        rSpeed: (Math.random()*0.15 + 0.02) * (Math.random()<.5?-1:1),
        color: colors[Math.floor(Math.random()*colors.length)],
        tilt: Math.random()*0.6,
        opacity: .9,
      });
    }
    confettiEndTime = performance.now() + (reduce ? 2500 : 5200);
    confettiTick();
  }

  function confettiTick(){
    const now = performance.now();
    ctx.clearRect(0,0,confettiCanvas.width, confettiCanvas.height);
    for(const p of confettiParts){
      p.x += Math.sin(p.tilt + now/600) * p.cx;
      p.y += p.cy;
      p.rot += p.rSpeed;
      if(p.y > confettiCanvas.height + 40) { // recycle for duration
        if(now < confettiEndTime){
          p.y = -20; p.x = Math.random()*confettiCanvas.width;
        }
      }
      ctx.save();
      ctx.globalAlpha = p.opacity;
      ctx.translate(p.x, p.y);
      ctx.rotate(p.rot);
      ctx.fillStyle = p.color;
      ctx.fillRect(-p.w/2, -p.h/2, p.w, p.h);
      ctx.restore();
    }
    if(now < confettiEndTime){ confettiRAF = requestAnimationFrame(confettiTick); }
    else { confettiRunning = false; }
  }

  function stopConfetti(){
    if(confettiRAF) cancelAnimationFrame(confettiRAF);
    ctx.clearRect(0,0,confettiCanvas.width, confettiCanvas.height);
    confettiParts = [];
    confettiRunning = false;
  }

  // ====== Happy Birthday (Web Audio melody) ======
  let songNodes = [];
  const NOTE_FREQ = {
    'A4':440.00, 'A#4':466.16, 'Bb4':466.16, 'B4':493.88, 'C5':523.25, 'C#5':554.37, 'Db5':554.37,
    'D5':587.33, 'D#5':622.25, 'Eb5':622.25, 'E5':659.25, 'F5':698.46, 'F#5':739.99, 'Gb5':739.99,
    'G4':392.00, 'G#4':415.30, 'Ab4':415.30, 'C4':261.63, 'D4':293.66, 'E4':329.63, 'F4':349.23, 'G5':783.99
  };
  // Melody in beats (quarter=1). Key of C, tempo=120 BPM.
  const MELODY = [
    ['G4',.5], ['G4',.5], ['A4',1], ['G4',1], ['C5',1], ['B4',2],
    ['G4',.5], ['G4',.5], ['A4',1], ['G4',1], ['D5',1], ['C5',2],
    ['G4',.5], ['G4',.5], ['G5',1], ['E5',1], ['C5',1], ['B4',1], ['A4',2],
    ['F5',.5], ['F5',.5], ['E5',1], ['C5',1], ['D5',1], ['C5',2],
  ];
  let tempo = 120; // BPM

  function scheduleNote(t0, freq, dur){
    if(!audioCtx) audioCtx = new (window.AudioContext || window.webkitAudioContext)();
    const osc = audioCtx.createOscillator();
    const gain = audioCtx.createGain();

    osc.type = 'triangle';
    osc.frequency.value = freq;

    // Envelope
    const atk = 0.01, rel = 0.22, sus = 0.7;
    gain.gain.setValueAtTime(0.0001, t0);
    gain.gain.linearRampToValueAtTime(0.28, t0+atk);
    gain.gain.linearRampToValueAtTime(0.22, t0+Math.max(atk, dur*0.5)); // gentle sustain
    gain.gain.exponentialRampToValueAtTime(0.0001, t0+dur+rel);

    osc.connect(gain).connect(audioCtx.destination);
    osc.start(t0);
    osc.stop(t0+dur+rel+0.01);

    songNodes.push(osc, gain);
  }

  function playHappyBirthday(){
    if(!audioCtx) audioCtx = new (window.AudioContext || window.webkitAudioContext)();
    audioCtx.resume(); // ensure running
    stopSong(); // in case
    const beat = 60/tempo; // seconds per quarter
    let t = audioCtx.currentTime + 0.05;
    for(const [n, beats] of MELODY){
      const freq = NOTE_FREQ[n] || 440;
      const dur = beat * beats * 0.95; // slightly staccato
      scheduleNote(t, freq, dur);
      t += beat * beats;
    }
  }

  function stopSong(){
    while(songNodes.length){
      const node = songNodes.pop();
      try{ node.disconnect(); }catch(_){}
      try{ node.stop && node.stop(0); }catch(_){}
    }
  }

  // ====== UI wiring ======
  startBtn.addEventListener('click', async ()=>{
    // (Re)start listening if not yet triggered
    if(triggered) relightCandles();
    await startMic();
  });

  fallbackBtn.addEventListener('click', ()=>{
    if(triggered) relightCandles();
    onBlow();
  });

  resetBtn.addEventListener('click', ()=>{
    relightCandles();
  });

  muteToggle.addEventListener('change', ()=>{
    muteLabel.textContent = muteToggle.checked ? '🔇 Song off' : '🔊 Song on';
  });

  // Developer/keyboard accessibility shortcut (Space = blow)
  window.addEventListener('keydown', (e)=>{
    if(e.code === 'Space'){ e.preventDefault(); if(!triggered) onBlow(); }
  });

  // Clean up on page hide
  document.addEventListener('visibilitychange', ()=>{
    if(document.hidden) stopMic();
  });

})();
</script>
</body>
</html>
