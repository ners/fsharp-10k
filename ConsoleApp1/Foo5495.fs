namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5495 =
    | Foo of Foo5494
    | Bar

[<RequireQualifiedAccess>]
module Foo5495 =
    let foo: Foo5495 = Foo5495.Foo Foo5494.foo

    let tryGetFoo (foo: Foo5495) : Foo5494 option =
        match foo with
        | Foo5495.Foo foo -> Some foo
        | Foo5495.Bar -> None
