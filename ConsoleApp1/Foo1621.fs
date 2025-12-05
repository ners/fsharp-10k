namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1621 =
    | Foo of Foo1620
    | Bar

[<RequireQualifiedAccess>]
module Foo1621 =
    let foo: Foo1621 = Foo1621.Foo Foo1620.foo

    let tryGetFoo (foo: Foo1621) : Foo1620 option =
        match foo with
        | Foo1621.Foo foo -> Some foo
        | Foo1621.Bar -> None
