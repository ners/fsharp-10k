namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2708 =
    | Foo of Foo2707
    | Bar

[<RequireQualifiedAccess>]
module Foo2708 =
    let foo: Foo2708 = Foo2708.Foo Foo2707.foo

    let tryGetFoo (foo: Foo2708) : Foo2707 option =
        match foo with
        | Foo2708.Foo foo -> Some foo
        | Foo2708.Bar -> None
