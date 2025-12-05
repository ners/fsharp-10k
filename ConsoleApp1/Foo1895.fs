namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1895 =
    | Foo of Foo1894
    | Bar

[<RequireQualifiedAccess>]
module Foo1895 =
    let foo: Foo1895 = Foo1895.Foo Foo1894.foo

    let tryGetFoo (foo: Foo1895) : Foo1894 option =
        match foo with
        | Foo1895.Foo foo -> Some foo
        | Foo1895.Bar -> None
