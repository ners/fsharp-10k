namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1482 =
    | Foo of Foo1481
    | Bar

[<RequireQualifiedAccess>]
module Foo1482 =
    let foo: Foo1482 = Foo1482.Foo Foo1481.foo

    let tryGetFoo (foo: Foo1482) : Foo1481 option =
        match foo with
        | Foo1482.Foo foo -> Some foo
        | Foo1482.Bar -> None
