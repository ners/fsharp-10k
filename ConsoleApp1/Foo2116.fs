namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2116 =
    | Foo of Foo2115
    | Bar

[<RequireQualifiedAccess>]
module Foo2116 =
    let foo: Foo2116 = Foo2116.Foo Foo2115.foo

    let tryGetFoo (foo: Foo2116) : Foo2115 option =
        match foo with
        | Foo2116.Foo foo -> Some foo
        | Foo2116.Bar -> None
