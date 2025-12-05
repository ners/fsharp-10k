namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9047 =
    | Foo of Foo9046
    | Bar

[<RequireQualifiedAccess>]
module Foo9047 =
    let foo: Foo9047 = Foo9047.Foo Foo9046.foo

    let tryGetFoo (foo: Foo9047) : Foo9046 option =
        match foo with
        | Foo9047.Foo foo -> Some foo
        | Foo9047.Bar -> None
