namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1529 =
    | Foo of Foo1528
    | Bar

[<RequireQualifiedAccess>]
module Foo1529 =
    let foo: Foo1529 = Foo1529.Foo Foo1528.foo

    let tryGetFoo (foo: Foo1529) : Foo1528 option =
        match foo with
        | Foo1529.Foo foo -> Some foo
        | Foo1529.Bar -> None
