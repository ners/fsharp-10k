namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1500 =
    | Foo of Foo1499
    | Bar

[<RequireQualifiedAccess>]
module Foo1500 =
    let foo: Foo1500 = Foo1500.Foo Foo1499.foo

    let tryGetFoo (foo: Foo1500) : Foo1499 option =
        match foo with
        | Foo1500.Foo foo -> Some foo
        | Foo1500.Bar -> None
