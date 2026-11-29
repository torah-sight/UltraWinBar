#!/usr/bin/env node
// Builds the documents of UltraWinBar in English, Hebrew and Russian from the units under root-docs/ (polydoc).
//
// Two places hold units: the repository root (its README) and this folder (the other documents). Each unit is a
// directory of root-docs/<DOCUMENT>/ with meta.js and body-N.md; the body carries every language behind
// ">>>>> lang=<code>" lines. The generated files (README.md, README.he.md, README.ru.md, ...) are never edited by hand:
// change the units and run "npm run docs:build". With --check nothing is written; the first difference is reported.

import path from 'node:path';
import { fileURLToPath } from 'node:url';

import { configure, buildRootDocs, writeRootDocs, checkRootDocs } from '@ktav-lang/polydoc';

const here = path.dirname(fileURLToPath(import.meta.url));
const repository = path.resolve(here, '..', '..', '..');

const places = [
  { dir: repository, documents: ['README'] },
  { dir: here, documents: ['CHANGELOG', 'STRUCTURE', 'clock-calendar', 'modern-theme'] },
];

function usage() {
  process.stderr.write(
    'usage: node build-docs.mjs [--check]\n' +
    '  (no arguments)  write README*.md and the documents of this folder in en, he and ru\n' +
    '  --check         verify that the written files match the units, without writing\n');
}

const args = process.argv.slice(2);
if (args.includes('-h') || args.includes('--help')) {
  usage();
  process.exit(0);
}
if (args.length > 1 || (args.length === 1 && args[0] !== '--check')) {
  usage();
  process.exit(1);
}
const check = args[0] === '--check';

let failed = false;
for (const place of places) {
  configure({ langs: ['en', 'he', 'ru'], rootDocuments: place.documents });
  let docs;
  try {
    docs = buildRootDocs(place.dir);
  } catch (error) {
    process.stderr.write(`build-docs: ${error.message}\n`);
    process.exit(1);
  }
  if (!check) {
    writeRootDocs(place.dir, docs);
    process.stdout.write(`build-docs: ${docs.size} document(s) in ${path.relative(repository, place.dir) || '.'}\n`);
    continue;
  }
  for (const problem of checkRootDocs(place.dir, docs)) {
    process.stderr.write(`build-docs --check: ${problem}\n`);
    failed = true;
  }
}
process.exit(failed ? 1 : 0);
