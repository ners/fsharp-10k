namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1449 =
    | Foo of Foo1448
    | Bar

[<RequireQualifiedAccess>]
module Foo1449 =
    let foo: Foo1449 = Foo1449.Foo Foo1448.foo

    let tryGetFoo (foo: Foo1449) : Foo1448 option =
        match foo with
        | Foo1449.Foo foo -> Some foo
        | Foo1449.Bar -> None
