namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9495 =
    | Foo of Foo9494
    | Bar

[<RequireQualifiedAccess>]
module Foo9495 =
    let foo: Foo9495 = Foo9495.Foo Foo9494.foo

    let tryGetFoo (foo: Foo9495) : Foo9494 option =
        match foo with
        | Foo9495.Foo foo -> Some foo
        | Foo9495.Bar -> None
