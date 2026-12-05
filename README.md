# Little Launchpad

A small, retro-inspired laptop home screen for grouping website shortcuts into app-like folders. It runs locally in your browser and saves your setup in that browser using `localStorage`.

## Open it

Open `index.html` in a current browser. No install or build step is needed. The Google Fonts import is optional; without internet, the browser uses the included serif and sans-serif fallbacks.

## What it can do

- Create, rename, recolor, icon, open, and delete folders
- Add, edit, remove, open, and drag to reorder website shortcuts
- Search across folder and app names; press `/` to focus search
- Quick access row, dark mode, and JSON backup export
- Layout adapts to laptop and mobile-sized screens

Shortcuts open websites in a new browser tab. A normal web page cannot organize or launch native Windows applications as though it were the operating system; this dashboard groups web links. Changes are stored in the current browser profile, so use **Export backup** before clearing browser data or moving to another computer.

## Publish on GitHub Pages

1. Create a new GitHub repository (for example, `little-launchpad`).
2. Upload `index.html`, `style.css`, `app.js`, and this `README.md` to the repository root.
3. In the repository, open **Settings  Pages**. Select **Deploy from a branch**, choose `main` and `/ (root)`, then save.
4. GitHub will show the published Pages URL in that section.

## Customize

Edit the `starter` object near the top of `app.js` to change the initial folders and shortcuts. Users can customize their own folders from the interface; their changes stay in their browser. Category folder illustrations are stored in `icons/`.

