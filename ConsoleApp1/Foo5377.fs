namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5377 =
    | Foo of Foo5376
    | Bar

[<RequireQualifiedAccess>]
module Foo5377 =
    let foo: Foo5377 = Foo5377.Foo Foo5376.foo

    let tryGetFoo (foo: Foo5377) : Foo5376 option =
        match foo with
        | Foo5377.Foo foo -> Some foo
        | Foo5377.Bar -> None
