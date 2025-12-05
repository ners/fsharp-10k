namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2800 =
    | Foo of Foo2799
    | Bar

[<RequireQualifiedAccess>]
module Foo2800 =
    let foo: Foo2800 = Foo2800.Foo Foo2799.foo

    let tryGetFoo (foo: Foo2800) : Foo2799 option =
        match foo with
        | Foo2800.Foo foo -> Some foo
        | Foo2800.Bar -> None
