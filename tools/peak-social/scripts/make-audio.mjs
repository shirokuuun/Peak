import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

// Original 120 BPM miniature score, synthesized from oscillators and seeded noise.
// No samples, external music, or source-video audio are used.
const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");
const rate = 48000;
const duration = 24;
const length = rate * duration;
const left = new Float64Array(length);
const right = new Float64Array(length);
let seed = 9417;
const noise = () => {
  seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0;
  return seed / 2147483648 - 1;
};
const freq = (midi) => 440 * 2 ** ((midi - 69) / 12);
function add(start, seconds, sound, gain = 1, pan = 0) {
  const offset = Math.round(start * rate);
  const a = Math.sqrt((1 - pan) / 2);
  const b = Math.sqrt((1 + pan) / 2);
  for (let i = 0; i < seconds * rate && offset + i < length; i++) {
    const t = i / rate;
    const value = sound(t, i) * gain;
    left[offset + i] += value * a;
    right[offset + i] += value * b;
  }
}
function pluck(start, midi, gain, pan = 0) {
  const f = freq(midi);
  const sound = (t) =>
    (Math.sin(2 * Math.PI * f * t) +
      0.26 * Math.sin(2 * Math.PI * f * 2.002 * t) +
      0.08 * Math.sin(2 * Math.PI * f * 3 * t)) *
    (1 - Math.exp(-t * 700)) *
    Math.exp(-t * 5);
  add(start, 1.5, sound, gain, pan);
  add(start + 0.25, 1.5, sound, gain * 0.17, -pan);
  add(start + 0.5, 1.5, sound, gain * 0.07, pan);
}
const chords = [
  [50, 57, 61, 66],
  [47, 54, 57, 62],
  [43, 50, 54, 59],
  [45, 52, 57, 61],
];
for (let bar = 0; bar < 12; bar++) {
  const chord = chords[Math.floor(bar / 2) % chords.length];
  const start = bar * 2;
  for (let voice = 0; voice < 4; voice++) {
    const f = freq(chord[voice] + 12);
    add(
      start,
      2.5,
      (t) =>
        Math.sin(Math.PI * Math.min(1, t / 0.4)) *
        Math.exp(-t * 0.3) *
        Math.sin(2 * Math.PI * f * t),
      0.026,
      voice / 2 - 0.75,
    );
  }
  for (let beat = 0; beat < 4; beat++) {
    const time = start + beat * 0.5;
    if (time < 22) {
      add(
        time,
        0.25,
        (t) =>
          Math.sin(2 * Math.PI * (47 * t + 3.8 * (1 - Math.exp(-t * 25)))) *
          Math.exp(-t * 22),
        0.19,
      );
      add(
        time,
        0.35,
        (t) =>
          Math.sin(2 * Math.PI * freq(chord[0] - 12) * t) *
          (1 - Math.exp(-t * 120)) *
          Math.exp(-t * 9),
        0.17,
      );
      add(
        time + 0.25,
        0.08,
        (t) => noise() * Math.exp(-t * 80),
        0.023,
        beat % 2 ? -0.4 : 0.4,
      );
      if (beat % 2) add(time, 0.1, (t) => noise() * Math.exp(-t * 45), 0.04);
    }
    if (bar < 11)
      pluck(
        time + (beat % 2 ? 0.25 : 0),
        chord[[2, 3, 1, 2][beat]] + 24,
        0.075,
        beat % 2 ? 0.4 : -0.4,
      );
  }
}
// A restrained rising sweep and soft click mark each editorial cut.
for (const boundary of [3, 6, 9, 10.5, 12, 15.5, 19, 21]) {
  add(
    boundary - 0.16,
    0.28,
    (t) => noise() * Math.sin((Math.PI * t) / 0.28) ** 2 * 0.045,
  );
  add(
    boundary,
    0.065,
    (t) =>
      (noise() * 0.22 + Math.sin(2 * Math.PI * 1400 * t) * 0.45) *
      Math.exp(-t * 85),
    0.12,
  );
}
pluck(21.1, 74, 0.12, -0.35);
pluck(21.24, 78, 0.09, 0.35);
pluck(21.4, 81, 0.08, 0);
let peak = 0;
for (let i = 0; i < length; i++) {
  const t = i / rate;
  const fade = Math.min(1, t / 0.04, (24 - t) / 1.6);
  left[i] *= fade;
  right[i] *= fade;
  peak = Math.max(peak, Math.abs(left[i]), Math.abs(right[i]));
}
const gain = 0.78 / peak;
const data = Buffer.alloc(44 + length * 4);
data.write("RIFF", 0);
data.writeUInt32LE(data.length - 8, 4);
data.write("WAVEfmt ", 8);
data.writeUInt32LE(16, 16);
data.writeUInt16LE(1, 20);
data.writeUInt16LE(2, 22);
data.writeUInt32LE(rate, 24);
data.writeUInt32LE(rate * 4, 28);
data.writeUInt16LE(4, 32);
data.writeUInt16LE(16, 34);
data.write("data", 36);
data.writeUInt32LE(length * 4, 40);
for (let i = 0; i < length; i++) {
  data.writeInt16LE(Math.round(left[i] * gain * 32767), 44 + i * 4);
  data.writeInt16LE(Math.round(right[i] * gain * 32767), 46 + i * 4);
}
fs.writeFileSync(path.join(root, "public", "peak-original.wav"), data);
console.log("Original stereo score: 24 seconds, 48 kHz, peak -2.16 dBFS.");
