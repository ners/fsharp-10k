namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5277 =
    | Foo of Foo5276
    | Bar

[<RequireQualifiedAccess>]
module Foo5277 =
    let foo: Foo5277 = Foo5277.Foo Foo5276.foo

    let tryGetFoo (foo: Foo5277) : Foo5276 option =
        match foo with
        | Foo5277.Foo foo -> Some foo
        | Foo5277.Bar -> None
