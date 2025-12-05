namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9555 =
    | Foo of Foo9554
    | Bar

[<RequireQualifiedAccess>]
module Foo9555 =
    let foo: Foo9555 = Foo9555.Foo Foo9554.foo

    let tryGetFoo (foo: Foo9555) : Foo9554 option =
        match foo with
        | Foo9555.Foo foo -> Some foo
        | Foo9555.Bar -> None
