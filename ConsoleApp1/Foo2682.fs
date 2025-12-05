namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2682 =
    | Foo of Foo2681
    | Bar

[<RequireQualifiedAccess>]
module Foo2682 =
    let foo: Foo2682 = Foo2682.Foo Foo2681.foo

    let tryGetFoo (foo: Foo2682) : Foo2681 option =
        match foo with
        | Foo2682.Foo foo -> Some foo
        | Foo2682.Bar -> None
