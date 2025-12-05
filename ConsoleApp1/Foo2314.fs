namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2314 =
    | Foo of Foo2313
    | Bar

[<RequireQualifiedAccess>]
module Foo2314 =
    let foo: Foo2314 = Foo2314.Foo Foo2313.foo

    let tryGetFoo (foo: Foo2314) : Foo2313 option =
        match foo with
        | Foo2314.Foo foo -> Some foo
        | Foo2314.Bar -> None
