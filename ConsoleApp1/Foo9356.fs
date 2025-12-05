namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9356 =
    | Foo of Foo9355
    | Bar

[<RequireQualifiedAccess>]
module Foo9356 =
    let foo: Foo9356 = Foo9356.Foo Foo9355.foo

    let tryGetFoo (foo: Foo9356) : Foo9355 option =
        match foo with
        | Foo9356.Foo foo -> Some foo
        | Foo9356.Bar -> None
