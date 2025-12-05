namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1446 =
    | Foo of Foo1445
    | Bar

[<RequireQualifiedAccess>]
module Foo1446 =
    let foo: Foo1446 = Foo1446.Foo Foo1445.foo

    let tryGetFoo (foo: Foo1446) : Foo1445 option =
        match foo with
        | Foo1446.Foo foo -> Some foo
        | Foo1446.Bar -> None
