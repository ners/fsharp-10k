namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1452 =
    | Foo of Foo1451
    | Bar

[<RequireQualifiedAccess>]
module Foo1452 =
    let foo: Foo1452 = Foo1452.Foo Foo1451.foo

    let tryGetFoo (foo: Foo1452) : Foo1451 option =
        match foo with
        | Foo1452.Foo foo -> Some foo
        | Foo1452.Bar -> None
