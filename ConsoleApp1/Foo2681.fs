namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2681 =
    | Foo of Foo2680
    | Bar

[<RequireQualifiedAccess>]
module Foo2681 =
    let foo: Foo2681 = Foo2681.Foo Foo2680.foo

    let tryGetFoo (foo: Foo2681) : Foo2680 option =
        match foo with
        | Foo2681.Foo foo -> Some foo
        | Foo2681.Bar -> None
