namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1603 =
    | Foo of Foo1602
    | Bar

[<RequireQualifiedAccess>]
module Foo1603 =
    let foo: Foo1603 = Foo1603.Foo Foo1602.foo

    let tryGetFoo (foo: Foo1603) : Foo1602 option =
        match foo with
        | Foo1603.Foo foo -> Some foo
        | Foo1603.Bar -> None
