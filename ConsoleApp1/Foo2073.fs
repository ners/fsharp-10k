namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2073 =
    | Foo of Foo2072
    | Bar

[<RequireQualifiedAccess>]
module Foo2073 =
    let foo: Foo2073 = Foo2073.Foo Foo2072.foo

    let tryGetFoo (foo: Foo2073) : Foo2072 option =
        match foo with
        | Foo2073.Foo foo -> Some foo
        | Foo2073.Bar -> None
