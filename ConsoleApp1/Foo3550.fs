namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3550 =
    | Foo of Foo3549
    | Bar

[<RequireQualifiedAccess>]
module Foo3550 =
    let foo: Foo3550 = Foo3550.Foo Foo3549.foo

    let tryGetFoo (foo: Foo3550) : Foo3549 option =
        match foo with
        | Foo3550.Foo foo -> Some foo
        | Foo3550.Bar -> None
