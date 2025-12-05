namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5359 =
    | Foo of Foo5358
    | Bar

[<RequireQualifiedAccess>]
module Foo5359 =
    let foo: Foo5359 = Foo5359.Foo Foo5358.foo

    let tryGetFoo (foo: Foo5359) : Foo5358 option =
        match foo with
        | Foo5359.Foo foo -> Some foo
        | Foo5359.Bar -> None
