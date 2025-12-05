namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5350 =
    | Foo of Foo5349
    | Bar

[<RequireQualifiedAccess>]
module Foo5350 =
    let foo: Foo5350 = Foo5350.Foo Foo5349.foo

    let tryGetFoo (foo: Foo5350) : Foo5349 option =
        match foo with
        | Foo5350.Foo foo -> Some foo
        | Foo5350.Bar -> None
