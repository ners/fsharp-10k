namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2784 =
    | Foo of Foo2783
    | Bar

[<RequireQualifiedAccess>]
module Foo2784 =
    let foo: Foo2784 = Foo2784.Foo Foo2783.foo

    let tryGetFoo (foo: Foo2784) : Foo2783 option =
        match foo with
        | Foo2784.Foo foo -> Some foo
        | Foo2784.Bar -> None
