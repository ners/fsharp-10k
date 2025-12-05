namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1463 =
    | Foo of Foo1462
    | Bar

[<RequireQualifiedAccess>]
module Foo1463 =
    let foo: Foo1463 = Foo1463.Foo Foo1462.foo

    let tryGetFoo (foo: Foo1463) : Foo1462 option =
        match foo with
        | Foo1463.Foo foo -> Some foo
        | Foo1463.Bar -> None
