namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1731 =
    | Foo of Foo1730
    | Bar

[<RequireQualifiedAccess>]
module Foo1731 =
    let foo: Foo1731 = Foo1731.Foo Foo1730.foo

    let tryGetFoo (foo: Foo1731) : Foo1730 option =
        match foo with
        | Foo1731.Foo foo -> Some foo
        | Foo1731.Bar -> None
