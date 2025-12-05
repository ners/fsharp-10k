namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9895 =
    | Foo of Foo9894
    | Bar

[<RequireQualifiedAccess>]
module Foo9895 =
    let foo: Foo9895 = Foo9895.Foo Foo9894.foo

    let tryGetFoo (foo: Foo9895) : Foo9894 option =
        match foo with
        | Foo9895.Foo foo -> Some foo
        | Foo9895.Bar -> None
