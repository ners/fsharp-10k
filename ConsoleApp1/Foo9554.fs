namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9554 =
    | Foo of Foo9553
    | Bar

[<RequireQualifiedAccess>]
module Foo9554 =
    let foo: Foo9554 = Foo9554.Foo Foo9553.foo

    let tryGetFoo (foo: Foo9554) : Foo9553 option =
        match foo with
        | Foo9554.Foo foo -> Some foo
        | Foo9554.Bar -> None
