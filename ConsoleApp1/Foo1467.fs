namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1467 =
    | Foo of Foo1466
    | Bar

[<RequireQualifiedAccess>]
module Foo1467 =
    let foo: Foo1467 = Foo1467.Foo Foo1466.foo

    let tryGetFoo (foo: Foo1467) : Foo1466 option =
        match foo with
        | Foo1467.Foo foo -> Some foo
        | Foo1467.Bar -> None
