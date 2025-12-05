namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5275 =
    | Foo of Foo5274
    | Bar

[<RequireQualifiedAccess>]
module Foo5275 =
    let foo: Foo5275 = Foo5275.Foo Foo5274.foo

    let tryGetFoo (foo: Foo5275) : Foo5274 option =
        match foo with
        | Foo5275.Foo foo -> Some foo
        | Foo5275.Bar -> None
