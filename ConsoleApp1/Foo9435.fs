namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9435 =
    | Foo of Foo9434
    | Bar

[<RequireQualifiedAccess>]
module Foo9435 =
    let foo: Foo9435 = Foo9435.Foo Foo9434.foo

    let tryGetFoo (foo: Foo9435) : Foo9434 option =
        match foo with
        | Foo9435.Foo foo -> Some foo
        | Foo9435.Bar -> None
