namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9478 =
    | Foo of Foo9477
    | Bar

[<RequireQualifiedAccess>]
module Foo9478 =
    let foo: Foo9478 = Foo9478.Foo Foo9477.foo

    let tryGetFoo (foo: Foo9478) : Foo9477 option =
        match foo with
        | Foo9478.Foo foo -> Some foo
        | Foo9478.Bar -> None
