namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1453 =
    | Foo of Foo1452
    | Bar

[<RequireQualifiedAccess>]
module Foo1453 =
    let foo: Foo1453 = Foo1453.Foo Foo1452.foo

    let tryGetFoo (foo: Foo1453) : Foo1452 option =
        match foo with
        | Foo1453.Foo foo -> Some foo
        | Foo1453.Bar -> None
