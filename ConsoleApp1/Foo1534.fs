namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1534 =
    | Foo of Foo1533
    | Bar

[<RequireQualifiedAccess>]
module Foo1534 =
    let foo: Foo1534 = Foo1534.Foo Foo1533.foo

    let tryGetFoo (foo: Foo1534) : Foo1533 option =
        match foo with
        | Foo1534.Foo foo -> Some foo
        | Foo1534.Bar -> None
