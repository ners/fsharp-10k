namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2847 =
    | Foo of Foo2846
    | Bar

[<RequireQualifiedAccess>]
module Foo2847 =
    let foo: Foo2847 = Foo2847.Foo Foo2846.foo

    let tryGetFoo (foo: Foo2847) : Foo2846 option =
        match foo with
        | Foo2847.Foo foo -> Some foo
        | Foo2847.Bar -> None
