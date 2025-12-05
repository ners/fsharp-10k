namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1485 =
    | Foo of Foo1484
    | Bar

[<RequireQualifiedAccess>]
module Foo1485 =
    let foo: Foo1485 = Foo1485.Foo Foo1484.foo

    let tryGetFoo (foo: Foo1485) : Foo1484 option =
        match foo with
        | Foo1485.Foo foo -> Some foo
        | Foo1485.Bar -> None
