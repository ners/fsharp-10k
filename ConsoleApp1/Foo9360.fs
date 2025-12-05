namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9360 =
    | Foo of Foo9359
    | Bar

[<RequireQualifiedAccess>]
module Foo9360 =
    let foo: Foo9360 = Foo9360.Foo Foo9359.foo

    let tryGetFoo (foo: Foo9360) : Foo9359 option =
        match foo with
        | Foo9360.Foo foo -> Some foo
        | Foo9360.Bar -> None
