namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2768 =
    | Foo of Foo2767
    | Bar

[<RequireQualifiedAccess>]
module Foo2768 =
    let foo: Foo2768 = Foo2768.Foo Foo2767.foo

    let tryGetFoo (foo: Foo2768) : Foo2767 option =
        match foo with
        | Foo2768.Foo foo -> Some foo
        | Foo2768.Bar -> None
