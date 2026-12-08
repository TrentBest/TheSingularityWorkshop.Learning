import { readdir, readFile, writeFile } from "node:fs/promises";
import path from "node:path";

const root = path.resolve(process.argv[2] ?? "_site");
const style = `
<style id="singularity-jazz-hands-style">
#singularity-jazz-hands{position:fixed;right:14px;bottom:14px;z-index:10000;display:flex;align-items:center;gap:8px;padding:7px 11px;border:1px solid #f4cf78;border-radius:999px;background:rgba(10,14,25,.94);color:#ffe6a3;text-decoration:none;box-shadow:0 0 22px #f4cf7833;font:800 10px/1.2 ui-monospace,Consolas,monospace;letter-spacing:.14em}
#singularity-jazz-hands .hands{display:inline-block;font:normal 22px/1 system-ui,sans-serif;transform-origin:50% 70%;animation:singularity-jazz 1.8s ease-in-out infinite}
@keyframes singularity-jazz{0%,100%{transform:rotate(-9deg) scale(1)}50%{transform:rotate(9deg) scale(1.12)}}
@media(prefers-reduced-motion:reduce){#singularity-jazz-hands .hands{animation:none}}
@media(max-width:520px){#singularity-jazz-hands{right:7px;bottom:7px}}
</style>`;
const link = `<a id="singularity-jazz-hands" href="https://trentbest.github.io/StoryBuilder/" aria-label="Return to the StoryBuilder experience and explore connected Workshop destinations"><span class="hands" aria-hidden="true">👐</span><span>JAZZ HANDS</span></a>`;

async function htmlFiles(directory) {
  const entries = await readdir(directory, { withFileTypes: true });
  const files = [];
  for (const entry of entries) {
    const full = path.join(directory, entry.name);
    if (entry.isDirectory()) files.push(...await htmlFiles(full));
    else if (entry.isFile() && entry.name.toLowerCase().endsWith(".html")) files.push(full);
  }
  return files;
}

const files = await htmlFiles(root);
if (files.length === 0) throw new Error(`No HTML documents found under ${root}`);

for (const file of files) {
  let html = await readFile(file, "utf8");
  if (!html.includes("</head>") || !html.includes("</body>"))
    throw new Error(`Cannot stamp a document without </head> and </body>: ${file}`);

  if (html.includes('id="singularity-jazz-hands"')) {
    if (!html.includes('href="https://trentbest.github.io/StoryBuilder/"'))
      throw new Error(`Existing Jazz Hands marker has no StoryBuilder return route: ${file}`);
    if (!html.includes('id="singularity-jazz-hands-style"'))
      html = html.replace("</head>", `${style}\n</head>`);
  } else {
    html = html.replace("</head>", `${style}\n</head>`).replace("</body>", `${link}\n</body>`);
  }
  await writeFile(file, html, "utf8");
}

for (const file of files) {
  const html = await readFile(file, "utf8");
  if (!html.includes('id="singularity-jazz-hands"') ||
      !html.includes('href="https://trentbest.github.io/StoryBuilder/"') ||
      !html.includes('id="singularity-jazz-hands-style"'))
    throw new Error(`Jazz Hands signature validation failed: ${file}`);
}

console.log(`Jazz Hands: stamped and validated ${files.length} HTML document(s) under ${root}.`);
