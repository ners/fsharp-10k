namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9507 =
    | Foo of Foo9506
    | Bar

[<RequireQualifiedAccess>]
module Foo9507 =
    let foo: Foo9507 = Foo9507.Foo Foo9506.foo

    let tryGetFoo (foo: Foo9507) : Foo9506 option =
        match foo with
        | Foo9507.Foo foo -> Some foo
        | Foo9507.Bar -> None
