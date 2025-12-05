namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1826 =
    | Foo of Foo1825
    | Bar

[<RequireQualifiedAccess>]
module Foo1826 =
    let foo: Foo1826 = Foo1826.Foo Foo1825.foo

    let tryGetFoo (foo: Foo1826) : Foo1825 option =
        match foo with
        | Foo1826.Foo foo -> Some foo
        | Foo1826.Bar -> None
