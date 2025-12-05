namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1790 =
    | Foo of Foo1789
    | Bar

[<RequireQualifiedAccess>]
module Foo1790 =
    let foo: Foo1790 = Foo1790.Foo Foo1789.foo

    let tryGetFoo (foo: Foo1790) : Foo1789 option =
        match foo with
        | Foo1790.Foo foo -> Some foo
        | Foo1790.Bar -> None
