namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5276 =
    | Foo of Foo5275
    | Bar

[<RequireQualifiedAccess>]
module Foo5276 =
    let foo: Foo5276 = Foo5276.Foo Foo5275.foo

    let tryGetFoo (foo: Foo5276) : Foo5275 option =
        match foo with
        | Foo5276.Foo foo -> Some foo
        | Foo5276.Bar -> None
