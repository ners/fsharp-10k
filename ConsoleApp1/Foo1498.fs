namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1498 =
    | Foo of Foo1497
    | Bar

[<RequireQualifiedAccess>]
module Foo1498 =
    let foo: Foo1498 = Foo1498.Foo Foo1497.foo

    let tryGetFoo (foo: Foo1498) : Foo1497 option =
        match foo with
        | Foo1498.Foo foo -> Some foo
        | Foo1498.Bar -> None
