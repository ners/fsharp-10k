namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2156 =
    | Foo of Foo2155
    | Bar

[<RequireQualifiedAccess>]
module Foo2156 =
    let foo: Foo2156 = Foo2156.Foo Foo2155.foo

    let tryGetFoo (foo: Foo2156) : Foo2155 option =
        match foo with
        | Foo2156.Foo foo -> Some foo
        | Foo2156.Bar -> None
