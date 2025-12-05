namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1880 =
    | Foo of Foo1879
    | Bar

[<RequireQualifiedAccess>]
module Foo1880 =
    let foo: Foo1880 = Foo1880.Foo Foo1879.foo

    let tryGetFoo (foo: Foo1880) : Foo1879 option =
        match foo with
        | Foo1880.Foo foo -> Some foo
        | Foo1880.Bar -> None
