namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2566 =
    | Foo of Foo2565
    | Bar

[<RequireQualifiedAccess>]
module Foo2566 =
    let foo: Foo2566 = Foo2566.Foo Foo2565.foo

    let tryGetFoo (foo: Foo2566) : Foo2565 option =
        match foo with
        | Foo2566.Foo foo -> Some foo
        | Foo2566.Bar -> None
