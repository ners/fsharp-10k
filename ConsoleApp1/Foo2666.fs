namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2666 =
    | Foo of Foo2665
    | Bar

[<RequireQualifiedAccess>]
module Foo2666 =
    let foo: Foo2666 = Foo2666.Foo Foo2665.foo

    let tryGetFoo (foo: Foo2666) : Foo2665 option =
        match foo with
        | Foo2666.Foo foo -> Some foo
        | Foo2666.Bar -> None
