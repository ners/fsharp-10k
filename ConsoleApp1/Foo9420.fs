namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9420 =
    | Foo of Foo9419
    | Bar

[<RequireQualifiedAccess>]
module Foo9420 =
    let foo: Foo9420 = Foo9420.Foo Foo9419.foo

    let tryGetFoo (foo: Foo9420) : Foo9419 option =
        match foo with
        | Foo9420.Foo foo -> Some foo
        | Foo9420.Bar -> None
