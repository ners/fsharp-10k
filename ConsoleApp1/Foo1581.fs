namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1581 =
    | Foo of Foo1580
    | Bar

[<RequireQualifiedAccess>]
module Foo1581 =
    let foo: Foo1581 = Foo1581.Foo Foo1580.foo

    let tryGetFoo (foo: Foo1581) : Foo1580 option =
        match foo with
        | Foo1581.Foo foo -> Some foo
        | Foo1581.Bar -> None
