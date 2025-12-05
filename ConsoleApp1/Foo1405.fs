namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1405 =
    | Foo of Foo1404
    | Bar

[<RequireQualifiedAccess>]
module Foo1405 =
    let foo: Foo1405 = Foo1405.Foo Foo1404.foo

    let tryGetFoo (foo: Foo1405) : Foo1404 option =
        match foo with
        | Foo1405.Foo foo -> Some foo
        | Foo1405.Bar -> None
