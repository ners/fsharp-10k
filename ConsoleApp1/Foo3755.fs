namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3755 =
    | Foo of Foo3754
    | Bar

[<RequireQualifiedAccess>]
module Foo3755 =
    let foo: Foo3755 = Foo3755.Foo Foo3754.foo

    let tryGetFoo (foo: Foo3755) : Foo3754 option =
        match foo with
        | Foo3755.Foo foo -> Some foo
        | Foo3755.Bar -> None
