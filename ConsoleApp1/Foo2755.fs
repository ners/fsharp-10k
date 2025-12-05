namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2755 =
    | Foo of Foo2754
    | Bar

[<RequireQualifiedAccess>]
module Foo2755 =
    let foo: Foo2755 = Foo2755.Foo Foo2754.foo

    let tryGetFoo (foo: Foo2755) : Foo2754 option =
        match foo with
        | Foo2755.Foo foo -> Some foo
        | Foo2755.Bar -> None
