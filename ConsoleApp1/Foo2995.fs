namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2995 =
    | Foo of Foo2994
    | Bar

[<RequireQualifiedAccess>]
module Foo2995 =
    let foo: Foo2995 = Foo2995.Foo Foo2994.foo

    let tryGetFoo (foo: Foo2995) : Foo2994 option =
        match foo with
        | Foo2995.Foo foo -> Some foo
        | Foo2995.Bar -> None
