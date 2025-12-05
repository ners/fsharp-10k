namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1592 =
    | Foo of Foo1591
    | Bar

[<RequireQualifiedAccess>]
module Foo1592 =
    let foo: Foo1592 = Foo1592.Foo Foo1591.foo

    let tryGetFoo (foo: Foo1592) : Foo1591 option =
        match foo with
        | Foo1592.Foo foo -> Some foo
        | Foo1592.Bar -> None
