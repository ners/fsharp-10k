namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1499 =
    | Foo of Foo1498
    | Bar

[<RequireQualifiedAccess>]
module Foo1499 =
    let foo: Foo1499 = Foo1499.Foo Foo1498.foo

    let tryGetFoo (foo: Foo1499) : Foo1498 option =
        match foo with
        | Foo1499.Foo foo -> Some foo
        | Foo1499.Bar -> None
