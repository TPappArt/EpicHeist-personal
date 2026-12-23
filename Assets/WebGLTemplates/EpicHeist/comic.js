// The comics: "intro" after loading, the others at the big moments of the story. The panels are
// film strips and the words are pictures, both made by Tools/Models/trailer.py. The game calls
// EpicHeistComic.play(name) and waits for isDone(). prepare(name) loads the pictures ahead.
(function () {
  "use strict";

  var FPS = 12;
  var EASE = "cubic-bezier(.16, 1, .3, 1)", BOUNCE = "cubic-bezier(.3, 1.7, .5, 1)";

  // box: left, top, width, height in percent of the page. shape: corners in percent of the box.
  // hold: how long until the next panel, in ms. It gets shorter once the cops are there.
  // words: [name, x, y in percent of the panel, width of 540, tilt, delay in ms]
  var SCENES = {};

  SCENES.intro = [
    [
      { name: "p1", frames: 20, size: [760, 400], box: [2.5, 1.5, 95, 26], shape: [0, 0, 100, 0, 100, 92, 0, 100], hold: 2300, time: 900,
        from: "translateY(-115%) rotate(-3deg)",
        words: [["midnight", 27, 20, 230, -2, 500], ["tiptoe", 66, 91, 190, 3, 1100]] },
      { name: "p2", frames: 18, size: [400, 520], box: [2.5, 28, 46.5, 36.5], shape: [0, 5, 100, 0, 94, 100, 0, 96], hold: 1900, time: 750,
        from: "translateX(-120%) skewX(12deg)",
        words: [["code", 54, 12, 222, 1, 450], ["click", 37, 90, 165, -6, 900]] },
      { name: "p3", frames: 16, size: [400, 520], box: [49, 27.2, 48.5, 37], shape: [3, 1, 100, 0, 100, 97, -2.5, 100], hold: 1500, time: 600,
        from: "scale(.2) rotate(25deg)",
        words: [["clunk", 52, 90, 215, -7, 350]] },
      { name: "p4", frames: 18, size: [760, 460], box: [2.5, 65.2, 95, 33.3], shape: [0, 0, 100, 1, 100, 100, 0, 100], hold: 1900, time: 650,
        from: "translateY(110%) rotate(4deg)",
        words: [["boat", 21, 15, 165, -2, 300], ["rich", 74, 11, 205, 3, 650]] }
    ],
    [
      { name: "p5", frames: 14, size: [760, 420], box: [2.5, 1.5, 95, 24.5], shape: [0, 0, 100, 0, 100, 100, 0, 90], hold: 1050, time: 420,
        from: "translateX(130%) skewX(-22deg)",
        words: [["siren", 38, 20, 300, -5, 200]] },
      { name: "p6", frames: 14, size: [440, 560], box: [2.5, 25.1, 46, 36], shape: [0, 0, 100, 3.5, 92, 100, 0, 97], hold: 950, time: 380,
        from: "scale(2.3) rotate(-14deg)",
        words: [["swear", 50, 11, 232, -5, 150]] },
      { name: "p7", frames: 18, size: [440, 560], box: [48, 26.5, 49.5, 34.8], shape: [2, 0, 100, 1.5, 100, 100, -5, 98], hold: 1600, time: 340,
        from: "translateX(120%) rotate(9deg)",
        words: [["run", 62, 7, 188, 5, 120], ["sandwich", 32, 90, 176, -2, 650]] },
      { name: "p8", frames: 14, size: [760, 480], box: [2.5, 61.8, 95, 36.7], shape: [0, 0, 100, 3, 100, 100, 0, 100], hold: 1150, time: 320,
        from: "translateX(-130%) skewX(28deg)",
        words: [["vroom", 38, 21, 285, -6, 150], ["drive", 26, 92, 235, -2, 500]] },
      { name: "p9", frames: 18, size: [560, 700], box: [7, 9, 86, 78], shape: [0, 1, 100, 0, 99, 100, 1, 99], hold: 4600, time: 700, final: true,
        from: "translateY(-125%) rotate(-16deg)", tilt: -2,
        words: [["years", 40, 3, 292, -3, 700], ["worth", 71, 23, 165, 3, 1500], ["out", 50, 97, 375, 2, 2300]] }
    ]
  ];

  SCENES.fake = [[
    { name: "fake1", frames: 14, size: [760, 480], box: [2.5, 1.5, 95, 33], shape: [0, 0, 100, 0, 100, 94, 0, 100], hold: 2600, time: 800,
      from: "translateY(-115%) rotate(-3deg)",
      words: [["fake_day", 28, 8, 225, -2, 350], ["fake_got", 25, 88, 205, 2, 1000]] },
    { name: "fake2", frames: 14, size: [420, 560], box: [2.5, 35, 58, 44], shape: [0, 3, 100, 0, 95, 100, 0, 97], hold: 2300, time: 650,
      from: "translateX(-120%) skewX(12deg)",
      words: [["fake_drip", 28, 8, 120, -6, 500], ["fake_wet", 118, 22, 180, 3, 900]] },
    { name: "fake3", frames: 14, size: [640, 560], box: [5, 44, 90, 51], shape: [0, 2, 100, 0, 99, 99, 1, 100], hold: 3600, time: 500, final: true,
      from: "scale(.2) rotate(25deg)", tilt: 2,
      words: [["fake_ha", 50, 8, 390, -5, 350], ["fake_sal", 50, 95, 285, -2, 1300]] }
  ]];

  SCENES.fingers = [[
    { name: "fing1", frames: 16, size: [760, 440], box: [2.5, 1.5, 95, 29], shape: [0, 0, 100, 0, 100, 92, 0, 100], hold: 2300, time: 850,
      from: "translateX(115%) rotate(3deg)",
      words: [["fing_night", 29, 12, 262, -2, 450], ["fing_tip", 70, 92, 190, 3, 1000]] },
    { name: "fing2", frames: 12, size: [420, 520], box: [2.5, 31, 46.5, 35], shape: [0, 5, 100, 0, 94, 100, 0, 97], hold: 1900, time: 600,
      from: "translateX(-120%) skewX(12deg)",
      words: [["fing_came", 52, 92, 190, -2, 500]] },
    { name: "fing3", frames: 12, size: [420, 520], box: [49, 30.2, 48.5, 35.8], shape: [3, 1, 100, 0, 100, 97, -2.5, 100], hold: 1700, time: 500,
      from: "translateY(-120%) rotate(9deg)",
      words: [["fing_van", 56, 9, 170, 2, 450]] },
    { name: "fing4", frames: 16, size: [760, 460], box: [2.5, 66.8, 95, 31.7], shape: [0, 0, 100, 2, 100, 100, 0, 100], hold: 3800, time: 420,
      from: "translateX(-130%) skewX(28deg)",
      words: [["fing_vroom", 34, 14, 270, -6, 250], ["fing_two", 60, 91, 330, 1, 1100]] }
  ]];

  SCENES.sal = [[
    { name: "sal1", frames: 14, size: [760, 480], box: [2.5, 1.5, 95, 33], shape: [0, 0, 100, 0, 100, 100, 0, 94], hold: 2300, time: 900,
      from: "translateY(-115%) rotate(3deg)",
      words: [["sal_night", 30, 9, 262, -2, 400], ["sal_boom", 68, 90, 270, -5, 700]] },
    { name: "sal2", frames: 14, size: [640, 640], box: [2.5, 34, 95, 36], shape: [0, 0, 100, 5, 100, 96, 0, 100], hold: 2400, time: 420,
      from: "scale(2.3) rotate(-14deg)",
      words: [["sal_who", 24, 24, 245, -7, 300]] },
    { name: "sal3", frames: 14, size: [760, 440], box: [2.5, 70, 95, 28.5], shape: [0, 4, 100, 0, 100, 100, 0, 100], hold: 3200, time: 600,
      from: "translateY(110%) rotate(-4deg)",
      words: [["sal_call", 20, 6, 180, -2, 250], ["sal_yes", 62, 92, 260, -4, 900]] }
  ]];

  SCENES.deed = [[
    { name: "deed1", frames: 16, size: [760, 520], box: [2.5, 1.5, 95, 36], shape: [0, 0, 100, 0, 100, 95, 0, 100], hold: 3600, time: 900,
      from: "translateY(-115%) rotate(-3deg)",
      words: [["deed_year", 25, 7, 205, -2, 350], ["deed_bet", 78, 14, 185, 2, 900], ["deed_flush", 24, 92, 185, -2, 1800]] },
    { name: "deed2", frames: 12, size: [420, 520], box: [39, 37.5, 58.5, 42], shape: [0, 3, 100, 0, 100, 97, 5, 100], hold: 1800, time: 420,
      from: "translateX(120%) rotate(9deg)",
      words: [["deed_no", -6, 26, 250, -7, 250]] },
    { name: "deed3", frames: 16, size: [640, 560], box: [5, 45, 90, 50], shape: [0, 1, 100, 0, 99, 100, 1, 99], hold: 4600, time: 700, final: true,
      from: "translateY(-125%) rotate(-16deg)", tilt: -2,
      words: [["deed_hid", 50, 96, 410, 1, 900]] }
  ]];

  SCENES.castle = [[
    { name: "castle1", frames: 16, size: [640, 720], box: [2.5, 1.5, 95, 62], shape: [0, 0, 100, 0, 100, 97, 0, 100], hold: 3000, time: 1000,
      from: "translateY(-115%) rotate(-3deg)",
      words: [["castle_here", 40, 7, 330, -2, 700]] },
    { name: "castle2", frames: 14, size: [760, 480], box: [2.5, 63, 95, 35.5], shape: [0, 0, 100, 3, 100, 100, 0, 100], hold: 3400, time: 550,
      from: "translateX(-130%) skewX(28deg)",
      words: [["castle_floors", 23, 10, 180, -3, 400], ["castle_ready", 80, 92, 170, 3, 1100]] }
  ]];

  SCENES.ending = [[
    { name: "end1", frames: 14, size: [760, 420], box: [2.5, 1.5, 95, 28], shape: [0, 0, 100, 0, 100, 92, 0, 100], hold: 2100, time: 420,
      from: "translateX(-130%) skewX(-22deg)",
      words: [["end_stop", 77, 15, 215, 6, 300], ["end_run", 20, 10, 125, -4, 800]] },
    { name: "end2", frames: 14, size: [420, 600], box: [2.5, 30, 46.5, 39.5], shape: [0, 5, 100, 0, 94, 100, 0, 98], hold: 2500, time: 700,
      from: "translateY(-120%) rotate(-9deg)",
      words: [["end_mine", 46, 90, 195, -2, 600]] },
    { name: "end3", frames: 14, size: [420, 520], box: [49, 29.2, 48.5, 40.3], shape: [3, 1, 100, 0, 100, 98, -2.5, 100], hold: 2300, time: 550,
      from: "translateX(120%) rotate(9deg)",
      words: [["end_dish", 64, 11, 150, 3, 500]] },
    { name: "end4", frames: 18, size: [760, 500], box: [2.5, 70.2, 95, 28.3], shape: [0, 0, 100, 2, 100, 100, 0, 100], hold: 5600, time: 700,
      from: "scale(.2) rotate(25deg)",
      words: [["end_end", 50, 6, 300, -4, 500], ["end_friday", 50, 95, 400, 1, 2000]] }
  ]];

  var stage = document.querySelector("#stage"), root = document.querySelector("#comic");
  var pictures = {}, waiting = 0, running = false, finished = false, scene = null;
  var still = window.matchMedia && matchMedia("(prefers-reduced-motion: reduce)").matches;
  var next = null, timer = 0, closing = 0;

  function load(name) {
    if (name in pictures) return;
    var image = new Image();
    ++waiting;
    image.onload = function () { --waiting; };
    image.onerror = function () { pictures[name] = null; --waiting; };
    image.src = "comic/" + name + ".webp?b=" + version;
    pictures[name] = image;
  }

  function polygon(shape) {
    var points = [];
    for (var i = 0; i < shape.length; i += 2) points.push(shape[i] + "% " + shape[i + 1] + "%");
    return "polygon(" + points.join(",") + ")";
  }

  // The picture is cut along the same shape, a few pixels smaller, so the black behind it is the border.
  function inner(shape, width, height, line) {
    var out = [];
    for (var i = 0; i < 8; i += 2) {
      var left = i === 0 || i === 6, top = i < 4;
      out.push(shape[i] + (left ? 1 : -1) * line / width * 100, shape[i + 1] + (top ? 1 : -1) * line / height * 100);
    }
    return polygon(out);
  }

  function animate(element, from, to, time, ease, delay) {
    if (!element.animate) {
      Object.keys(to).forEach(function (key) { element.style[key] = to[key]; });
      return;
    }
    element.animate([from, to], { duration: still ? 1 : time, easing: ease, delay: still ? 0 : delay || 0, fill: "both" });
  }

  function film(panel, canvas) {
    var strip = pictures[panel.name], context = canvas.getContext("2d");
    var w = panel.size[0], h = panel.size[1], start = 0, last = -1;
    if (!strip) return;

    function draw(frame) {
      // Cover the panel, whatever shape the screen gives it.
      var fit = Math.max(canvas.width / w, canvas.height / h);
      var sw = canvas.width / fit, sh = canvas.height / fit;
      context.drawImage(strip, frame % 4 * w + (w - sw) / 2, Math.floor(frame / 4) * h + (h - sh) / 2, sw, sh, 0, 0, canvas.width, canvas.height);
    }

    function tick(now) {
      if (!running) return;
      start = start || now;
      var frame = still ? panel.frames - 1 : Math.min(panel.frames - 1, Math.floor((now - start) / 1000 * FPS));
      if (frame !== last) draw(last = frame);
      if (frame < panel.frames - 1) requestAnimationFrame(tick);
    }
    draw(0);
    requestAnimationFrame(tick);
  }

  function show(panel, page) {
    var u = stage.clientWidth / 540;
    var width = stage.clientWidth * panel.box[2] / 100, height = stage.clientHeight * panel.box[3] / 100;

    if (panel.final) {
      var shade = document.createElement("div");
      shade.className = "shade";
      page.appendChild(shade);
      shade.offsetWidth;
      shade.style.opacity = 1;
    }

    var holder = document.createElement("div");
    holder.className = panel.final ? "panel final" : "panel";
    ["left", "top", "width", "height"].forEach(function (side, i) { holder.style[side] = panel.box[i] + "%"; });

    var frame = document.createElement("div"), canvas = document.createElement("canvas");
    var sharp = Math.min(window.devicePixelRatio || 1, 2);
    frame.className = "frame";
    frame.style.clipPath = polygon(panel.shape);
    canvas.width = Math.round(width * sharp);
    canvas.height = Math.round(height * sharp);
    canvas.style.clipPath = inner(panel.shape, width, height, 4.5 * u);
    frame.appendChild(canvas);
    holder.appendChild(frame);
    page.appendChild(holder);
    film(panel, canvas);

    animate(holder, { transform: panel.from, opacity: 1 }, { transform: "rotate(" + (panel.tilt || 0) + "deg)", opacity: 1 }, panel.time, EASE);

    panel.words.forEach(function (word) {
      if (!pictures[word[0]]) return;
      var spot = document.createElement("div"), image = pictures[word[0]].cloneNode();
      spot.className = "word";
      spot.style.left = word[1] + "%";
      spot.style.top = word[2] + "%";
      image.style.setProperty("--w", word[3]);
      image.alt = "";
      image.draggable = false;
      spot.appendChild(image);
      holder.appendChild(spot);
      animate(image, { transform: "scale(0) rotate(" + (word[4] - 20) + "deg)", opacity: 1 }, { transform: "scale(1) rotate(" + word[4] + "deg)", opacity: 1 }, 380, BOUNCE, word[5]);
    });
  }

  function after(ms, action) {
    clearTimeout(timer);
    next = action;
    timer = setTimeout(action, ms);
  }

  function run(pageNumber, panelNumber, page) {
    if (!running) return;

    if (panelNumber === scene[pageNumber].length) {
      if (pageNumber === scene.length - 1) return finish();

      // The next page lies under the one that is turned.
      var fresh = newPage(page);
      page.classList.add("turned");
      return after(380, function () { run(pageNumber + 1, 0, fresh); });
    }

    var panel = scene[pageNumber][panelNumber];
    show(panel, page);
    after(panel.hold, function () { run(pageNumber, panelNumber + 1, page); });
  }

  function newPage(before) {
    var page = document.createElement("div");
    page.className = "page";
    root.insertBefore(page, before || root.firstChild);
    return page;
  }

  function finish() {
    if (!running) return;
    running = false;
    clearTimeout(timer);
    window.removeEventListener("keydown", onKey, true);
    window.removeEventListener("keyup", stop, true);
    finished = true;
    root.style.opacity = 0;
    closing = setTimeout(function () { root.hidden = true; root.innerHTML = ""; }, 380);
    document.querySelector("#unity-canvas").focus();
  }

  // The game must not see taps and keys that are meant for the comic.
  function stop(event) { event.stopImmediatePropagation(); }

  function onKey(event) {
    stop(event);
    if (event.repeat) return;
    if (event.key === "Escape") finish();
    else if (event.key === " " || event.key === "Enter" || event.key === "ArrowRight") next();
  }

  function prepare(name) {
    (SCENES[name] || []).forEach(function (page) {
      page.forEach(function (panel) {
        load(panel.name);
        panel.words.forEach(function (word) { load(word[0]); });
      });
    });
  }

  // Slow connection: rather go on with the game than wait for the pictures for long.
  function play(name) {
    if (running) return;
    scene = SCENES[name];
    finished = !scene;
    if (finished) return;
    prepare(name);
    var patience = name === "intro" ? 0 : 6000, started = Date.now();

    (function check() {
      if (waiting === 0) begin();
      else if (Date.now() - started >= patience) finished = true;
      else setTimeout(check, 100);
    })();
  }

  function resize() { root.style.setProperty("--u", stage.clientWidth / 540 + "px"); }

  function begin() {
    if (!pictures[scene[0][0].name]) {
      finished = true;
      return;
    }

    running = true;
    clearTimeout(closing);
    root.innerHTML = "";
    resize();

    var skip = document.createElement("button");
    skip.id = "skip";
    skip.textContent = "Skip \u25b8\u25b8";
    skip.onclick = function (event) { event.stopPropagation(); finish(); };
    root.appendChild(skip);

    window.addEventListener("keydown", onKey, true);
    window.addEventListener("keyup", stop, true);

    root.hidden = false;
    root.style.opacity = 1;
    run(0, 0, newPage());
  }

  // A tap brings in the next panel right away.
  root.onclick = function () { if (running && next) next(); };
  ["mousedown", "mouseup", "touchstart", "touchend", "pointerdown", "pointerup"].forEach(function (kind) {
    root.addEventListener(kind, function (event) { event.stopPropagation(); }, { passive: true });
  });
  window.addEventListener("resize", resize);
  prepare("intro");

  window.EpicHeistComic = { play: play, prepare: prepare, isDone: function () { return finished; } };
})();
