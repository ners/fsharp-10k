namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2884 =
    | Foo of Foo2883
    | Bar

[<RequireQualifiedAccess>]
module Foo2884 =
    let foo: Foo2884 = Foo2884.Foo Foo2883.foo

    let tryGetFoo (foo: Foo2884) : Foo2883 option =
        match foo with
        | Foo2884.Foo foo -> Some foo
        | Foo2884.Bar -> None
