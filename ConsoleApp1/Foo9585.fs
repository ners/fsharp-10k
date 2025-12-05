namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9585 =
    | Foo of Foo9584
    | Bar

[<RequireQualifiedAccess>]
module Foo9585 =
    let foo: Foo9585 = Foo9585.Foo Foo9584.foo

    let tryGetFoo (foo: Foo9585) : Foo9584 option =
        match foo with
        | Foo9585.Foo foo -> Some foo
        | Foo9585.Bar -> None
