namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6551 =
    | Foo of Foo6550
    | Bar

[<RequireQualifiedAccess>]
module Foo6551 =
    let foo: Foo6551 = Foo6551.Foo Foo6550.foo

    let tryGetFoo (foo: Foo6551) : Foo6550 option =
        match foo with
        | Foo6551.Foo foo -> Some foo
        | Foo6551.Bar -> None
