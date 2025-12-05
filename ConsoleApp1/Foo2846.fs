namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2846 =
    | Foo of Foo2845
    | Bar

[<RequireQualifiedAccess>]
module Foo2846 =
    let foo: Foo2846 = Foo2846.Foo Foo2845.foo

    let tryGetFoo (foo: Foo2846) : Foo2845 option =
        match foo with
        | Foo2846.Foo foo -> Some foo
        | Foo2846.Bar -> None
