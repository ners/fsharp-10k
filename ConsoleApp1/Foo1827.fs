namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1827 =
    | Foo of Foo1826
    | Bar

[<RequireQualifiedAccess>]
module Foo1827 =
    let foo: Foo1827 = Foo1827.Foo Foo1826.foo

    let tryGetFoo (foo: Foo1827) : Foo1826 option =
        match foo with
        | Foo1827.Foo foo -> Some foo
        | Foo1827.Bar -> None
