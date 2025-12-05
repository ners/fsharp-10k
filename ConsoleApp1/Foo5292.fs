namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5292 =
    | Foo of Foo5291
    | Bar

[<RequireQualifiedAccess>]
module Foo5292 =
    let foo: Foo5292 = Foo5292.Foo Foo5291.foo

    let tryGetFoo (foo: Foo5292) : Foo5291 option =
        match foo with
        | Foo5292.Foo foo -> Some foo
        | Foo5292.Bar -> None
