namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9859 =
    | Foo of Foo9858
    | Bar

[<RequireQualifiedAccess>]
module Foo9859 =
    let foo: Foo9859 = Foo9859.Foo Foo9858.foo

    let tryGetFoo (foo: Foo9859) : Foo9858 option =
        match foo with
        | Foo9859.Foo foo -> Some foo
        | Foo9859.Bar -> None
