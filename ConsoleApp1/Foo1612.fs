namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1612 =
    | Foo of Foo1611
    | Bar

[<RequireQualifiedAccess>]
module Foo1612 =
    let foo: Foo1612 = Foo1612.Foo Foo1611.foo

    let tryGetFoo (foo: Foo1612) : Foo1611 option =
        match foo with
        | Foo1612.Foo foo -> Some foo
        | Foo1612.Bar -> None
