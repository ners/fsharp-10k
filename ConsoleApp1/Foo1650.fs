namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1650 =
    | Foo of Foo1649
    | Bar

[<RequireQualifiedAccess>]
module Foo1650 =
    let foo: Foo1650 = Foo1650.Foo Foo1649.foo

    let tryGetFoo (foo: Foo1650) : Foo1649 option =
        match foo with
        | Foo1650.Foo foo -> Some foo
        | Foo1650.Bar -> None
