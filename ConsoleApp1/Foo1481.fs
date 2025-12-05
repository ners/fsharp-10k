namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1481 =
    | Foo of Foo1480
    | Bar

[<RequireQualifiedAccess>]
module Foo1481 =
    let foo: Foo1481 = Foo1481.Foo Foo1480.foo

    let tryGetFoo (foo: Foo1481) : Foo1480 option =
        match foo with
        | Foo1481.Foo foo -> Some foo
        | Foo1481.Bar -> None
