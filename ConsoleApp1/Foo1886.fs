namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1886 =
    | Foo of Foo1885
    | Bar

[<RequireQualifiedAccess>]
module Foo1886 =
    let foo: Foo1886 = Foo1886.Foo Foo1885.foo

    let tryGetFoo (foo: Foo1886) : Foo1885 option =
        match foo with
        | Foo1886.Foo foo -> Some foo
        | Foo1886.Bar -> None
