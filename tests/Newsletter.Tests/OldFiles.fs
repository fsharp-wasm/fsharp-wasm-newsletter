/// Files that the designer saved in the first format (`"format": "fsharp-wasm-newsletter/1"`, a document and a profile, no envelope), written by the codec of 2027-01-01 (4e85f2c): they must go on opening
/// whatever the designer writes now.  Not to be regenerated: a fixture that follows the writer proves nothing.
module Newsletter.OldFiles

/// `Sample.issue` with the Bootstrap profile.
let issueBootstrap = """{
  "format": "fsharp-wasm-newsletter/1",
  "document": {
    "name": "The Weekly #1",
    "subject": "Small software, big difference",
    "preheader": "Three short stories about programs that stay out of the way.",
    "lang": "en",
    "blocks": [
      {
        "type": "image",
        "url": "https://placehold.co/600x240/0d6efd/ffffff/png?text=The+Weekly",
        "alt": "The Weekly — a newsletter about small, fast software",
        "link": "",
        "align": "center",
        "size": 100
      },
      {
        "type": "heading",
        "text": "Small software, big difference",
        "align": "left",
        "level": 1
      },
      {
        "type": "paragraph",
        "text": "Hello,\n\nthis issue is about programs that start quickly and stay out of the way. Three short stories, one idea each — **read what interests you**, skip the rest.",
        "align": "left"
      },
      {
        "type": "button",
        "text": "Read the main story",
        "url": "https://example.com/story",
        "align": "center",
        "variant": "primary"
      },
      {
        "type": "divider"
      },
      {
        "type": "heading",
        "text": "Also this week",
        "align": "left",
        "level": 2
      },
      {
        "type": "columns",
        "text": "**Faster starts.** A module that is a few kilobytes loads before the page has finished painting. [How we measured](https://example.com/measure)",
        "text2": "**Fewer dependencies.** Every package you add is code you answer for. _Choose them like colleagues._"
      },
      {
        "type": "quote",
        "text": "Simplicity is a prerequisite for reliability.",
        "text2": "Edsger W. Dijkstra"
      },
      {
        "type": "spacer",
        "size": 24
      },
      {
        "type": "footer",
        "text": "You are receiving this because you subscribed to The Weekly.",
        "text2": "Example Ltd · 1 Main Street · 12345 Town",
        "url": "{{unsubscribe_url}}"
      }
    ]
  },
  "profile": {
    "name": "Bootstrap 5.3",
    "stylesheet": "https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css",
    "script": "",
    "tokens": {
      "primary": "#0d6efd",
      "onPrimary": "#ffffff",
      "secondary": "#6c757d",
      "onSecondary": "#ffffff",
      "text": "#212529",
      "muted": "#6c757d",
      "canvas": "#f8f9fa",
      "surface": "#ffffff",
      "border": "#dee2e6",
      "font": "-apple-system, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif",
      "size": "16",
      "radius": "6",
      "width": "600"
    },
    "classes": {
      "container": "container py-4",
      "h1": "display-6 fw-bold mb-3",
      "h2": "h3 fw-semibold mb-3",
      "h3": "h5 fw-semibold mb-2",
      "p": "mb-3",
      "button-primary": "btn btn-primary",
      "button-secondary": "btn btn-secondary",
      "button-outline": "btn btn-outline-primary",
      "quote": "blockquote border-start border-4 ps-3 my-4",
      "divider": "my-4",
      "image": "img-fluid",
      "footer": "text-body-secondary small mt-4",
      "row": "row g-4",
      "col": "col-md-6",
      "left": "text-start",
      "center": "text-center",
      "right": "text-end"
    }
  }
}"""

/// A document of no blocks with a name, a subject, a preheader and a language, with the Tailwind profile.
let smallTailwind = """{
  "format": "fsharp-wasm-newsletter/1",
  "document": {
    "name": "Old work",
    "subject": "kept",
    "preheader": "pre",
    "lang": "de",
    "blocks": []
  },
  "profile": {
    "name": "Tailwind CSS 3",
    "stylesheet": "",
    "script": "https://cdn.tailwindcss.com/3.4.16",
    "tokens": {
      "primary": "#2563eb",
      "onPrimary": "#ffffff",
      "secondary": "#475569",
      "onSecondary": "#ffffff",
      "text": "#0f172a",
      "muted": "#475569",
      "canvas": "#f1f5f9",
      "surface": "#ffffff",
      "border": "#e2e8f0",
      "font": "ui-sans-serif, system-ui, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif",
      "size": "16",
      "radius": "8",
      "width": "600"
    },
    "classes": {
      "container": "mx-auto max-w-2xl px-4 py-8",
      "h1": "text-3xl font-bold tracking-tight mb-4",
      "h2": "text-2xl font-semibold mb-3",
      "h3": "text-xl font-semibold mb-2",
      "p": "mb-4 leading-relaxed",
      "button-primary": "inline-block rounded-lg bg-blue-600 px-5 py-3 font-semibold text-white no-underline hover:bg-blue-700",
      "button-secondary": "inline-block rounded-lg bg-slate-600 px-5 py-3 font-semibold text-white no-underline hover:bg-slate-700",
      "button-outline": "inline-block rounded-lg border border-blue-600 px-5 py-3 font-semibold text-blue-700 no-underline hover:bg-blue-50",
      "quote": "border-l-4 border-blue-600 pl-4 my-6 italic",
      "divider": "my-6 border-slate-200",
      "image": "max-w-full h-auto",
      "footer": "mt-8 text-sm text-slate-600",
      "row": "grid gap-6 md:grid-cols-2",
      "col": "",
      "left": "text-left",
      "center": "text-center",
      "right": "text-right"
    }
  }
}"""
