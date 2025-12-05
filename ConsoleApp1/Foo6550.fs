namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6550 =
    | Foo of Foo6549
    | Bar

[<RequireQualifiedAccess>]
module Foo6550 =
    let foo: Foo6550 = Foo6550.Foo Foo6549.foo

    let tryGetFoo (foo: Foo6550) : Foo6549 option =
        match foo with
        | Foo6550.Foo foo -> Some foo
        | Foo6550.Bar -> None
