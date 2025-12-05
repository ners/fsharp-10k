namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3279 =
    | Foo of Foo3278
    | Bar

[<RequireQualifiedAccess>]
module Foo3279 =
    let foo: Foo3279 = Foo3279.Foo Foo3278.foo

    let tryGetFoo (foo: Foo3279) : Foo3278 option =
        match foo with
        | Foo3279.Foo foo -> Some foo
        | Foo3279.Bar -> None
