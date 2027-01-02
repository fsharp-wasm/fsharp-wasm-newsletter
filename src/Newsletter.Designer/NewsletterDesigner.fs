/// The designer as a browser module: hosts the program of `Newsletter.Studio` in the page, keeps the library of projects in the store that the address of the page asks for (the browser's local storage by
/// default: an index, and each project under a key of its own: `Newsletter.Projects`) and does the copying.  The page (web/index.html) calls `start`.
module Newsletter.Designer.NewsletterDesigner

open FSharp.Wasm.Elmish
open Browser.Elmish
open Newsletter
open Newsletter.Studio

/// Where the projects are kept: the store that the address of the page asks for (`?store=local`, the default, `?store=indexeddb`, or a server), with no prefix, so that the keys of the library are the
/// ones that the designer has always used and what a person saved before is where it was.
let private store : FSharp.Wasm.Store.Store = Browser.Stores.ofLocation ""

/// What a store answered, as text: "" when there is nothing (or it could not be read: the reason goes to the person).
let private textOf (dispatch: Msg -> unit) (r: Result<string option, string>) : string =
    match r with
    | Ok(Some t) -> t
    | Ok None -> ""
    | Error reason -> dispatch (StoreFailed reason); ""

/// An answer that only says whether it worked: what did not is told to the person.
let private told (dispatch: Msg -> unit) (ok: unit -> unit) (r: Result<unit, string>) : unit =
    match r with
    | Ok() -> ok ()
    | Error reason -> dispatch (StoreFailed reason)

/// The preview is an iframe in a sandbox that cannot touch this page: it and the designer talk through messages.
let private previewFrame = "iframe.preview-frame"

let private run' (effect: Effect) : Cmd<Msg> =
    match effect with
    // a project that is kept is stamped with the time (a pure `update` has no clock); no id: nothing is open, so nothing is kept
    | Save(id, json) ->
        if id = "" then Cmd.none
        else Cmd.ofFunction (fun dispatch -> store.Save (Projects.projectKey id) json (told dispatch (fun () -> dispatch (Saved(id, Browser.Timing.now ())))))
    | SaveIndex json -> Cmd.ofFunction (fun dispatch -> store.Save Projects.indexKey json (told dispatch ignore))
    | Load(id, intent) ->
        Cmd.ofFunction (fun dispatch ->
            store.Load (Projects.projectKey id) (fun r ->
                let json = textOf dispatch r
                dispatch (Loaded(id, intent, (if json = "" then None else Some json)))))
    | Erase key -> Cmd.ofFunction (fun dispatch -> store.Remove key (told dispatch ignore))
    | Clipboard text -> Cmd.ofFunction (fun dispatch -> Browser.Clipboard.writeText text (fun () -> dispatch (Copied true)) (fun _ -> dispatch (Copied false)))
    | SaveFile(fileName, mimeType, text) -> Cmd.ofFunction (fun _ -> Browser.Files.download fileName mimeType text)
    | ToPreview json -> Cmd.ofFunction (fun _ -> Browser.Events.postToFrame previewFrame json)
    | ScrollBy dy -> Cmd.ofFunction (fun _ -> Browser.Dom.scrollBy 0.0 dy)
    // the places are measured when the frame comes, after the scroll that was asked for before it
    | NextFrame -> Cmd.ofFunction (fun dispatch -> Browser.Timing.requestAnimationFrame (fun () -> dispatch (Frame(Browser.Dom.viewportHeight (), Browser.Events.measureSlots (), Browser.Timing.now ()))) |> ignore)

/// Reads what the designer starts from (the index, the project it was left on when the index names one, the single project of the versions before the library) and tells Studio, with the time: Studio
/// decides what they make.  A store that answers later (IndexedDB, a server) is waited for: the page shows the sample issue until it has answered.
let private boot (dispatch: Msg -> unit) : unit =
    store.Load Projects.indexKey (fun indexAnswer ->
        let index = textOf dispatch indexAnswer
        let after (current: string) =
            store.Load Projects.legacyKey (fun legacyAnswer -> dispatch (Boot(index, current, textOf dispatch legacyAnswer, Browser.Timing.now ())))
        match Projects.libraryOfJson index with
        | Some library -> store.Load (Projects.projectKey library.Current) (fun currentAnswer -> after (textOf dispatch currentAnswer))
        | None -> after "")

let private init () : Model * Cmd<Msg> =
    let hear : Cmd<Msg> = Cmd.ofFunction (fun dispatch -> Browser.Events.onFrameMessage previewFrame (fun json -> dispatch (FromPreview json)))
    Studio.init, Cmd.batch [ hear; Cmd.ofFunction boot ]

let private update (model: Model) (msg: Msg) : Model * Cmd<Msg> =
    let next, effects = Studio.update msg model
    next, effects |> List.map run' |> Cmd.batch

let start () : unit =
    Loop.run "app" { Init = init; Update = update; Subscribe = fun _ -> [] } View.view
