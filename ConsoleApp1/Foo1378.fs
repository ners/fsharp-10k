namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1378 =
    | Foo of Foo1377
    | Bar

[<RequireQualifiedAccess>]
module Foo1378 =
    let foo: Foo1378 = Foo1378.Foo Foo1377.foo

    let tryGetFoo (foo: Foo1378) : Foo1377 option =
        match foo with
        | Foo1378.Foo foo -> Some foo
        | Foo1378.Bar -> None
