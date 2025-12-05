namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2970 =
    | Foo of Foo2969
    | Bar

[<RequireQualifiedAccess>]
module Foo2970 =
    let foo: Foo2970 = Foo2970.Foo Foo2969.foo

    let tryGetFoo (foo: Foo2970) : Foo2969 option =
        match foo with
        | Foo2970.Foo foo -> Some foo
        | Foo2970.Bar -> None
