# Customize buttons, dial artwork, and profiles

This guide covers the normal in-app workflow. You do not need to edit JSON, write code, or rebuild MasterHub for routine artwork and profile changes.

## 1. Change a button's image or icon

1. Open the deck/canvas view and select the LCD key you want to change.
2. In the right-hand key inspector, open **Image**.
3. Choose one:
   - **Icon library** for a built-in icon.
   - **All icons** for the categorized built-in glyph gallery.
   - **Upload image** to choose artwork from your computer.
4. Use the image fit/transform controls shown for uploaded artwork to adjust how it sits on the key.
5. Use the color and text controls to keep the label readable against the artwork.
6. Use **Remove image** to clear the uploaded image and return to the key's normal icon/label presentation.

The key's **Action** tab controls what pressing the key does; the **Image** tab controls how it looks. You can change one without having to redesign the other.

Picked images are copied into MasterHub's local media store when possible, so moving or deleting the original source file should not break the profile. For portable profile sharing, export a `.mhdeck` package as described below.

## 2. Change the rotary dial image

1. In the deck/canvas view, select the **Dial** module.
2. In the right-hand Dial inspector, choose **Upload image**.
3. Select a square image. The dial display is rendered to a 240 × 240 image for the circular IPS screen.
4. Keep important text, faces, and symbols away from the outer edge: the physical display is round and edge content can be clipped or become hard to read.
5. Use the dial color and brightness controls to coordinate the display with the profile.
6. Use the clear/trash control to remove the custom image.

A 240 × 240 PNG is a good starting point. The dial image is rendered to the round screen; do not design it like a wide rectangular monitor. The Command Bridge is a separate live-telemetry display mode, so select the appropriate display mode for the profile's intended use.

## 3. Create a profile for another game or activity

1. Open **Profiles**.
2. Enter a clear name in the new-profile field, then choose **New**. This creates a separate blank profile.
3. If you want a quicker start, choose **From a ready-made profile** and use a template such as **Game action bar** or **Everyday desk** when it fits.
4. Activate the new profile and edit its keys, faders, knobs, rollers, dial image, and colors in the deck editor.
5. To switch automatically when a game or app opens, choose **Link app** on that profile and select the relevant running or installed application. MasterHub can then switch to that profile when the linked app is in the foreground, when Smart Profiles is enabled.
6. If you do not link an app, you can activate the profile manually from the Profiles page.

For Star Citizen, the installed catalog includes Ship Controls, Personal Controls, and eight vehicle-class profiles. Keep the existing 15-key layout and artwork style; create additional profiles only when there is a genuinely different set of controls. Ship Controls remains Home/default, while Windows Controls remains the desktop fallback.

## 4. Create home-computer and family profiles

Profiles are not limited to games. Use **New** or a suitable template to create layouts such as:

- **Home - Shared PC:** media, volume, screenshots, lock screen, common applications.
- **Family - Parent:** the shortcuts and application controls that person uses.
- **Family - Child:** a simpler set of approved shortcuts and learning/homework tools.
- **Work or Study:** communication, documents, browser, and productivity actions.

These are examples, not preconfigured safety restrictions. A MasterHub profile does not enforce Windows parental controls, permissions, or account privacy. A profile linked to an application can auto-switch when that app is foreground; otherwise choose it manually.

**Privacy distinction:** profiles stored in one Windows account are all part of that account and are not password-protected from one another. For separate family settings, files, and Windows permissions, create separate Windows user accounts. MasterHub stores each Windows user's profiles and media under that user's own `%APPDATA%\MasterHub` folder.

## 5. Back up or move a profile with its pictures

On the Profiles page, use the export icon on the profile's row:

- **MasterHub package (`.mhdeck`)** — preferred. Includes the profile and supported pictures used by keys, pages, folders, wallpapers, and the dial. It excludes credentials and sound files.
- **JSON (`.json`)** — settings only. It does not bundle the image files.

To bring a profile to this PC, use **Import** and select the `.mhdeck` package. Import creates a **new profile**; it does not overwrite an existing one. If the package contains actions that can run programs, open files/websites, send hotkeys, or type text, MasterHub shows a review/confirmation before saving it.

For portable artwork, use PNG, JPG/JPEG, GIF, WebP, or SVG images. The package supports pictures up to 15 MB each and 100 MB total unpacked. Some media formats that can be used locally by a key (such as video or BMP/ICO artwork) are not included in a `.mhdeck` image package; use a supported image format when you need the artwork to travel with the profile.

## 6. A simple repeatable workflow

1. Create or duplicate a profile for the game/person/activity.
2. Give it a distinctive name and color identity.
3. Set each key's action, label, and image separately.
4. Add a dial image designed for the round 240 × 240 display.
5. Link an app only if automatic switching is wanted.
6. Test the actions in a safe context.
7. Export a `.mhdeck` backup before making major changes or sharing the profile.

Keep the original Star Citizen profiles exported as backups before experimenting. This makes it easy to try new artwork or layouts without losing the current setup.
