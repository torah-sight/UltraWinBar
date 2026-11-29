/** The mark of the program as a vector drawing: a glass panel with its Start button and two windows. */
const LOGO_SVG =
    '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32">'
    + '<rect width="32" height="32" rx="8" fill="#0f172a"/>'
    + '<rect x="3" y="9" width="26" height="14" rx="4.5" fill="none" stroke="#22d3ee" stroke-width="2"/>'
    + '<rect x="7" y="13" width="7" height="6" rx="1.8" fill="#22d3ee"/>'
    + '<rect x="17" y="13" width="9" height="2.4" rx="1.2" fill="#22d3ee"/>'
    + '<rect x="17" y="16.6" width="6" height="2.4" rx="1.2" fill="#22d3ee"/>'
    + '</svg>';

/** The icon of the site, embedded in the page as a data address: no separate file to serve. */
export const LOGO_URI = `data:image/svg+xml,${encodeURIComponent(LOGO_SVG)}`;
