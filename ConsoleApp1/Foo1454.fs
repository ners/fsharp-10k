namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1454 =
    | Foo of Foo1453
    | Bar

[<RequireQualifiedAccess>]
module Foo1454 =
    let foo: Foo1454 = Foo1454.Foo Foo1453.foo

    let tryGetFoo (foo: Foo1454) : Foo1453 option =
        match foo with
        | Foo1454.Foo foo -> Some foo
        | Foo1454.Bar -> None
