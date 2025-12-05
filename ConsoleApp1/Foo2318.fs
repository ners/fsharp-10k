namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2318 =
    | Foo of Foo2317
    | Bar

[<RequireQualifiedAccess>]
module Foo2318 =
    let foo: Foo2318 = Foo2318.Foo Foo2317.foo

    let tryGetFoo (foo: Foo2318) : Foo2317 option =
        match foo with
        | Foo2318.Foo foo -> Some foo
        | Foo2318.Bar -> None
