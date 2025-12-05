namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2075 =
    | Foo of Foo2074
    | Bar

[<RequireQualifiedAccess>]
module Foo2075 =
    let foo: Foo2075 = Foo2075.Foo Foo2074.foo

    let tryGetFoo (foo: Foo2075) : Foo2074 option =
        match foo with
        | Foo2075.Foo foo -> Some foo
        | Foo2075.Bar -> None
