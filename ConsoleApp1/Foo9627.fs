namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9627 =
    | Foo of Foo9626
    | Bar

[<RequireQualifiedAccess>]
module Foo9627 =
    let foo: Foo9627 = Foo9627.Foo Foo9626.foo

    let tryGetFoo (foo: Foo9627) : Foo9626 option =
        match foo with
        | Foo9627.Foo foo -> Some foo
        | Foo9627.Bar -> None
