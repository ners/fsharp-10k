namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1486 =
    | Foo of Foo1485
    | Bar

[<RequireQualifiedAccess>]
module Foo1486 =
    let foo: Foo1486 = Foo1486.Foo Foo1485.foo

    let tryGetFoo (foo: Foo1486) : Foo1485 option =
        match foo with
        | Foo1486.Foo foo -> Some foo
        | Foo1486.Bar -> None
