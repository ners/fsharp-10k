namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9366 =
    | Foo of Foo9365
    | Bar

[<RequireQualifiedAccess>]
module Foo9366 =
    let foo: Foo9366 = Foo9366.Foo Foo9365.foo

    let tryGetFoo (foo: Foo9366) : Foo9365 option =
        match foo with
        | Foo9366.Foo foo -> Some foo
        | Foo9366.Bar -> None
