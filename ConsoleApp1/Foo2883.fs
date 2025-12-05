namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2883 =
    | Foo of Foo2882
    | Bar

[<RequireQualifiedAccess>]
module Foo2883 =
    let foo: Foo2883 = Foo2883.Foo Foo2882.foo

    let tryGetFoo (foo: Foo2883) : Foo2882 option =
        match foo with
        | Foo2883.Foo foo -> Some foo
        | Foo2883.Bar -> None
