namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9600 =
    | Foo of Foo9599
    | Bar

[<RequireQualifiedAccess>]
module Foo9600 =
    let foo: Foo9600 = Foo9600.Foo Foo9599.foo

    let tryGetFoo (foo: Foo9600) : Foo9599 option =
        match foo with
        | Foo9600.Foo foo -> Some foo
        | Foo9600.Bar -> None
