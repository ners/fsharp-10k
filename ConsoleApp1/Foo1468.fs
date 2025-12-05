namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1468 =
    | Foo of Foo1467
    | Bar

[<RequireQualifiedAccess>]
module Foo1468 =
    let foo: Foo1468 = Foo1468.Foo Foo1467.foo

    let tryGetFoo (foo: Foo1468) : Foo1467 option =
        match foo with
        | Foo1468.Foo foo -> Some foo
        | Foo1468.Bar -> None
