namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3974 =
    | Foo of Foo3973
    | Bar

[<RequireQualifiedAccess>]
module Foo3974 =
    let foo: Foo3974 = Foo3974.Foo Foo3973.foo

    let tryGetFoo (foo: Foo3974) : Foo3973 option =
        match foo with
        | Foo3974.Foo foo -> Some foo
        | Foo3974.Bar -> None
