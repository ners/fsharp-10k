namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1682 =
    | Foo of Foo1681
    | Bar

[<RequireQualifiedAccess>]
module Foo1682 =
    let foo: Foo1682 = Foo1682.Foo Foo1681.foo

    let tryGetFoo (foo: Foo1682) : Foo1681 option =
        match foo with
        | Foo1682.Foo foo -> Some foo
        | Foo1682.Bar -> None
