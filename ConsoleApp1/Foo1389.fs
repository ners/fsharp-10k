namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1389 =
    | Foo of Foo1388
    | Bar

[<RequireQualifiedAccess>]
module Foo1389 =
    let foo: Foo1389 = Foo1389.Foo Foo1388.foo

    let tryGetFoo (foo: Foo1389) : Foo1388 option =
        match foo with
        | Foo1389.Foo foo -> Some foo
        | Foo1389.Bar -> None
