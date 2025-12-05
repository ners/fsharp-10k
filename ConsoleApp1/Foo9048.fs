namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9048 =
    | Foo of Foo9047
    | Bar

[<RequireQualifiedAccess>]
module Foo9048 =
    let foo: Foo9048 = Foo9048.Foo Foo9047.foo

    let tryGetFoo (foo: Foo9048) : Foo9047 option =
        match foo with
        | Foo9048.Foo foo -> Some foo
        | Foo9048.Bar -> None
