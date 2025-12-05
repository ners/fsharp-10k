namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2612 =
    | Foo of Foo2611
    | Bar

[<RequireQualifiedAccess>]
module Foo2612 =
    let foo: Foo2612 = Foo2612.Foo Foo2611.foo

    let tryGetFoo (foo: Foo2612) : Foo2611 option =
        match foo with
        | Foo2612.Foo foo -> Some foo
        | Foo2612.Bar -> None
