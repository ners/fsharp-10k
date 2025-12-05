namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1898 =
    | Foo of Foo1897
    | Bar

[<RequireQualifiedAccess>]
module Foo1898 =
    let foo: Foo1898 = Foo1898.Foo Foo1897.foo

    let tryGetFoo (foo: Foo1898) : Foo1897 option =
        match foo with
        | Foo1898.Foo foo -> Some foo
        | Foo1898.Bar -> None
