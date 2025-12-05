namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1881 =
    | Foo of Foo1880
    | Bar

[<RequireQualifiedAccess>]
module Foo1881 =
    let foo: Foo1881 = Foo1881.Foo Foo1880.foo

    let tryGetFoo (foo: Foo1881) : Foo1880 option =
        match foo with
        | Foo1881.Foo foo -> Some foo
        | Foo1881.Bar -> None
