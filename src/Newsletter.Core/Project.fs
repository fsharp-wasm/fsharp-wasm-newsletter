/// The project (an issue and the profile it is designed with) as an element tree of `FSharp.Wasm.Info`: `newsletter` over an `issue` (whose children are the blocks, each of the kind it is, with the properties of the
/// fields its kind uses, by the keys of the schema) and a `profile` (its tokens and classes as children).  It is what the file holds (fsharp-wasm-ide docs/editor-base.md, step 4a) and what a document of the data
/// layer would hold.  A block has no id in it: the place in the list is its id, as in a file of the first format.
module Newsletter.Project

open FSharp.Wasm.Graph
open FSharp.Wasm.Info
open Newsletter.Model
open Newsletter.Profile

[<Literal>]
let Root = "newsletter"

/// A number field is a number, the others are text.
let private isNumber (f: Field) : bool = (f = FLevel || f = FSize)

let blockToElement (b: Block) : Element =
    let props =
        [ for spec in fieldsOf b.Kind do
              let f = fieldOfKey spec.Key
              let v = getField f b
              if isNumber f then
                  match parseInt v with
                  | Some n -> yield spec.Key, Num(float n)
                  | None -> ()
              else yield spec.Key, Atom.Text v ]
    Element.leaf (kindKey b.Kind) props

/// The block of an element, with the id it is given; a kind that nobody knows is no block.  Every field goes through `setField`, so a number is clamped to what its kind allows, as when it is typed.
let blockOfElement (id: int) (e: Element) : Block option =
    kindOfKey e.Kind
    |> Option.map (fun kind ->
        fieldsOf kind
        |> List.fold (fun (b: Block) spec ->
            match Element.prop spec.Key e with
            | Atom.Text s -> setField (fieldOfKey spec.Key) s b
            | Num n -> setField (fieldOfKey spec.Key) (string (int n)) b
            | _ -> b) (blank kind id))

let private pairs (kind: string) (xs: (string * string) list) : Element list =
    xs |> List.map (fun (k, v) -> Element.leaf kind [ "name", Atom.Text k; "value", Atom.Text v ])

let private pairsOf (kind: string) (e: Element) : (string * string) list =
    e.Kids |> List.filter (fun k -> k.Kind = kind) |> List.map (fun k -> Element.str "name" k, Element.str "value" k)

let profileToElement (p: Profile) : Element =
    Element.node "profile" [ "name", Atom.Text p.Name; "stylesheet", Atom.Text p.Stylesheet; "script", Atom.Text p.Script ] (pairs "token" p.Tokens @ pairs "class" p.Classes)

let profileOfElement (e: Element) : Profile =
    { Name = (match Element.prop "name" e with Atom.Text s -> s | _ -> "Custom")
      Stylesheet = Element.str "stylesheet" e
      Script = Element.str "script" e
      Tokens = pairsOf "token" e
      Classes = pairsOf "class" e }

let toElement (d: Document) (p: Profile) : Element =
    let issue = Element.node "issue" [ "name", Atom.Text d.Name; "subject", Atom.Text d.Subject; "preheader", Atom.Text d.Preheader; "lang", Atom.Text d.Lang ] (d.Blocks |> List.map blockToElement)
    Element.node Root [] [ issue; profileToElement p ]

/// The issue and the profile of a project element; a project without a profile gets the default, a block of an unknown kind is left out (the rest of the issue is kept), and the ids are 1 to n.
let ofElement (e: Element) : (Document * Profile) option =
    if e.Kind <> Root then None
    else
        match e.Kids |> List.tryFind (fun k -> k.Kind = "issue") with
        | None -> None
        | Some issue ->
            let blocks = issue.Kids |> List.mapi (fun i b -> blockOfElement (i + 1) b) |> List.choose id
            let text name fallback = match Element.prop name issue with Atom.Text s -> s | _ -> fallback
            let document =
                { Name = text "name" "Untitled issue"; Subject = text "subject" ""; Preheader = text "preheader" ""; Lang = text "lang" "en"
                  Blocks = blocks; NextId = blocks.Length + 1 }
            let profile = match e.Kids |> List.tryFind (fun k -> k.Kind = "profile") with Some p -> profileOfElement p | None -> defaultProfile
            Some(document, profile)
