namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9904 =
    | Foo of Foo9903
    | Bar

[<RequireQualifiedAccess>]
module Foo9904 =
    let foo: Foo9904 = Foo9904.Foo Foo9903.foo

    let tryGetFoo (foo: Foo9904) : Foo9903 option =
        match foo with
        | Foo9904.Foo foo -> Some foo
        | Foo9904.Bar -> None
