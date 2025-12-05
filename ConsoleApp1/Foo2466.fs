namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2466 =
    | Foo of Foo2465
    | Bar

[<RequireQualifiedAccess>]
module Foo2466 =
    let foo: Foo2466 = Foo2466.Foo Foo2465.foo

    let tryGetFoo (foo: Foo2466) : Foo2465 option =
        match foo with
        | Foo2466.Foo foo -> Some foo
        | Foo2466.Bar -> None
