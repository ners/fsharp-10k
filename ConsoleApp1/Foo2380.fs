namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2380 =
    | Foo of Foo2379
    | Bar

[<RequireQualifiedAccess>]
module Foo2380 =
    let foo: Foo2380 = Foo2380.Foo Foo2379.foo

    let tryGetFoo (foo: Foo2380) : Foo2379 option =
        match foo with
        | Foo2380.Foo foo -> Some foo
        | Foo2380.Bar -> None
