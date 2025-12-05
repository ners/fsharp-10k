namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1075 =
    | Foo of Foo1074
    | Bar

[<RequireQualifiedAccess>]
module Foo1075 =
    let foo: Foo1075 = Foo1075.Foo Foo1074.foo

    let tryGetFoo (foo: Foo1075) : Foo1074 option =
        match foo with
        | Foo1075.Foo foo -> Some foo
        | Foo1075.Bar -> None
