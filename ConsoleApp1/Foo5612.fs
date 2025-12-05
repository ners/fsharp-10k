namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5612 =
    | Foo of Foo5611
    | Bar

[<RequireQualifiedAccess>]
module Foo5612 =
    let foo: Foo5612 = Foo5612.Foo Foo5611.foo

    let tryGetFoo (foo: Foo5612) : Foo5611 option =
        match foo with
        | Foo5612.Foo foo -> Some foo
        | Foo5612.Bar -> None
