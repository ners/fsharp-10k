namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1647 =
    | Foo of Foo1646
    | Bar

[<RequireQualifiedAccess>]
module Foo1647 =
    let foo: Foo1647 = Foo1647.Foo Foo1646.foo

    let tryGetFoo (foo: Foo1647) : Foo1646 option =
        match foo with
        | Foo1647.Foo foo -> Some foo
        | Foo1647.Bar -> None
