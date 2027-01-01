// Serve the Expo static export locally, including direct requests for /characters.
const { readFile } = require('node:fs/promises');
const http = require('node:http');
const path = require('node:path');

const root = path.resolve(__dirname, '../dist');
const types = {
  '.html': 'text/html; charset=utf-8',
  '.css': 'text/css',
  '.js': 'text/javascript',
  '.json': 'application/json',
  '.ttf': 'font/ttf',
  '.woff2': 'font/woff2',
  '.woff': 'font/woff',
  '.png': 'image/png',
  '.jpg': 'image/jpeg',
  '.ico': 'image/x-icon',
  '.svg': 'image/svg+xml',
};

http
  .createServer(async (req, res) => {
    try {
      let route = decodeURIComponent(new URL(req.url, 'http://localhost').pathname);
      if (route.endsWith('/')) route += 'index.html';
      if (!path.extname(route)) route += '.html';
      const file = path.resolve(root, '.' + route);
      if (!file.startsWith(root + path.sep)) throw new Error('Unknown route');
      const body = await readFile(file);
      res.writeHead(200, {
        'Content-Type': types[path.extname(file)] ?? 'application/octet-stream',
      });
      res.end(body);
    } catch {
      res.writeHead(404).end('Not found');
    }
  })
  .listen(4287, '127.0.0.1', () => console.log('BETCHU http://127.0.0.1:4287/'));
