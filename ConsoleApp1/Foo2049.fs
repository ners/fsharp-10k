namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2049 =
    | Foo of Foo2048
    | Bar

[<RequireQualifiedAccess>]
module Foo2049 =
    let foo: Foo2049 = Foo2049.Foo Foo2048.foo

    let tryGetFoo (foo: Foo2049) : Foo2048 option =
        match foo with
        | Foo2049.Foo foo -> Some foo
        | Foo2049.Bar -> None
