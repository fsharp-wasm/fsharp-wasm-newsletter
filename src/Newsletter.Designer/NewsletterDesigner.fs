/// The designer as a browser module: hosts the program of `Newsletter.Studio` in the page, keeps the library of projects in the browser's
/// local storage (an index, and each project under a key of its own: `Newsletter.Projects`) and does the copying.  The page (web/index.html) calls `start`.
module Newsletter.Designer.NewsletterDesigner

open FSharp.Wasm.Elmish
open Browser.Elmish
open Newsletter
open Newsletter.Studio

/// What the browser keeps under a key; "" when nothing.
let private read (key: string) : string =
    let value = Browser.Storage.Local.get key
    if isNull value then "" else value

/// The preview is an iframe in a sandbox that cannot touch this page: it and the designer talk through messages.
let private previewFrame = "iframe.preview-frame"

let private run' (effect: Effect) : Cmd<Msg> =
    match effect with
    // a project that is kept is stamped with the time (a pure `update` has no clock); no id: nothing is open, so nothing is kept
    | Save(id, json) ->
        if id = "" then Cmd.none
        else Cmd.ofFunction (fun dispatch -> Browser.Storage.Local.set (Projects.projectKey id) json; dispatch (Saved(id, Browser.Timing.now ())))
    | SaveIndex json -> Cmd.ofFunction (fun _ -> Browser.Storage.Local.set Projects.indexKey json)
    | Load(id, intent) ->
        Cmd.ofFunction (fun dispatch ->
            let json = read (Projects.projectKey id)
            dispatch (Loaded(id, intent, (if json = "" then None else Some json))))
    | Erase key -> Cmd.ofFunction (fun _ -> Browser.Storage.Local.remove key)
    | Clipboard text -> Cmd.ofFunction (fun dispatch -> Browser.Clipboard.writeText text (fun () -> dispatch (Copied true)) (fun _ -> dispatch (Copied false)))
    | SaveFile(fileName, mimeType, text) -> Cmd.ofFunction (fun _ -> Browser.Files.download fileName mimeType text)
    | ToPreview json -> Cmd.ofFunction (fun _ -> Browser.Events.postToFrame previewFrame json)
    | ScrollBy dy -> Cmd.ofFunction (fun _ -> Browser.Dom.scrollBy 0.0 dy)
    // the places are measured when the frame comes, after the scroll that was asked for before it
    | NextFrame -> Cmd.ofFunction (fun dispatch -> Browser.Timing.requestAnimationFrame (fun () -> dispatch (Frame(Browser.Dom.viewportHeight (), Browser.Events.measureSlots (), Browser.Timing.now ()))) |> ignore)

let private init () : Model * Cmd<Msg> =
    let hear : Cmd<Msg> = Cmd.ofFunction (fun dispatch -> Browser.Events.onFrameMessage previewFrame (fun json -> dispatch (FromPreview json)))
    // the index, the project it was left on (when it names one), the single project of the versions before the library, and the time: Studio decides what they make
    let index = read Projects.indexKey
    let current = (match Projects.libraryOfJson index with Some library -> read (Projects.projectKey library.Current) | None -> "")
    let model, effects = Studio.update (Boot(index, current, read Projects.legacyKey, Browser.Timing.now ())) Studio.init
    model, Cmd.batch [ hear; effects |> List.map run' |> Cmd.batch ]

let private update (model: Model) (msg: Msg) : Model * Cmd<Msg> =
    let next, effects = Studio.update msg model
    next, effects |> List.map run' |> Cmd.batch

let start () : unit =
    Loop.run "app" { Init = init; Update = update; Subscribe = fun _ -> [] } View.view
