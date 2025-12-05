namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3975 =
    | Foo of Foo3974
    | Bar

[<RequireQualifiedAccess>]
module Foo3975 =
    let foo: Foo3975 = Foo3975.Foo Foo3974.foo

    let tryGetFoo (foo: Foo3975) : Foo3974 option =
        match foo with
        | Foo3975.Foo foo -> Some foo
        | Foo3975.Bar -> None
