# Newsletter.Markup against FSharp.Wasm.Markdown.Inline (duplicates-2 #7)

Measured 2027-01-02: 25 inputs through `Markup.inlineHtml ""` and through `Markdown.Inline.parse` rendered the same way
(strong/em/a/code/s, `Html.escape`, `Markup.safeUrl` on links).  **14 are byte-equal, 11 differ.**  Every difference is syntax
that Markdown knows and the editor's dialect does not, plus one whitespace rule:

| input | Newsletter.Markup (today) | Markdown.Inline |
|---|---|---|
| `*i*` | literal `*i*` | `<em>` |
| `__b__` | literal | `<strong>` |
| `` `code` `` | literal | `<code>` |
| `~~s~~` | literal | `<s>` |
| `\*lit\*` | `\*lit\*` (backslashes stay) | `*lit*` |
| `a⏎b` (one newline) | `a<br>b` | `a b` (a soft break) |
| `[l]()` | `<a href="#">l</a>` | `l` |
| `https://auto.link` | text | a link |
| `**b _i_**` | one `<strong>` | three runs (`b `, `i` bold+italic) |
| `**b**_i_` | `_i_` literal (no space before `_`) | `<em>` |
| `_a_b_` | `<em>a</em>b_` | `<em>a_b</em>` |

Consequence: moving onto Markdown.Inline changes how files that authors already wrote render (a single newline in a
paragraph loses its `<br>`; `*x*`, `__x__` and backticks start to format), in the mail, the web version and the text
alternative alike.  That is a product decision, not a merge: the goldens would change on purpose.

Options: (a) keep the dialect, say so in `Markup.fs` (the escaper forwards already); (b) move to Markdown with the
single newline kept as a break (an adapter rule) and accept `*`, `__`, code, `~~` and autolinks as new syntax, with
the goldens re-recorded and a line in the editor's help; (c) as (b), but only after the maintainer has seen the
three outputs side by side.  Recommendation: (a) until there is a reason; the duplicate is ~60 lines and the behaviour
is fixed by goldens.  The script that printed the table is `fsharp-wasm-core/tools/` material only if (b) is chosen.

**Decision (coordinator, 2027-01-02): keep the dialect.** 25 inputs, 14 byte-equal, 11 differ; a move is not a merge, and no question to the maintainer is needed. Option (a) stands.
