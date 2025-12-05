namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2754 =
    | Foo of Foo2753
    | Bar

[<RequireQualifiedAccess>]
module Foo2754 =
    let foo: Foo2754 = Foo2754.Foo Foo2753.foo

    let tryGetFoo (foo: Foo2754) : Foo2753 option =
        match foo with
        | Foo2754.Foo foo -> Some foo
        | Foo2754.Bar -> None
