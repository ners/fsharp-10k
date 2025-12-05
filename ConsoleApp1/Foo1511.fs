namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1511 =
    | Foo of Foo1510
    | Bar

[<RequireQualifiedAccess>]
module Foo1511 =
    let foo: Foo1511 = Foo1511.Foo Foo1510.foo

    let tryGetFoo (foo: Foo1511) : Foo1510 option =
        match foo with
        | Foo1511.Foo foo -> Some foo
        | Foo1511.Bar -> None
