namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2709 =
    | Foo of Foo2708
    | Bar

[<RequireQualifiedAccess>]
module Foo2709 =
    let foo: Foo2709 = Foo2709.Foo Foo2708.foo

    let tryGetFoo (foo: Foo2709) : Foo2708 option =
        match foo with
        | Foo2709.Foo foo -> Some foo
        | Foo2709.Bar -> None
