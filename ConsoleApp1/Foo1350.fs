namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1350 =
    | Foo of Foo1349
    | Bar

[<RequireQualifiedAccess>]
module Foo1350 =
    let foo: Foo1350 = Foo1350.Foo Foo1349.foo

    let tryGetFoo (foo: Foo1350) : Foo1349 option =
        match foo with
        | Foo1350.Foo foo -> Some foo
        | Foo1350.Bar -> None
