namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1607 =
    | Foo of Foo1606
    | Bar

[<RequireQualifiedAccess>]
module Foo1607 =
    let foo: Foo1607 = Foo1607.Foo Foo1606.foo

    let tryGetFoo (foo: Foo1607) : Foo1606 option =
        match foo with
        | Foo1607.Foo foo -> Some foo
        | Foo1607.Bar -> None
