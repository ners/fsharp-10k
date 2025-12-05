namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2505 =
    | Foo of Foo2504
    | Bar

[<RequireQualifiedAccess>]
module Foo2505 =
    let foo: Foo2505 = Foo2505.Foo Foo2504.foo

    let tryGetFoo (foo: Foo2505) : Foo2504 option =
        match foo with
        | Foo2505.Foo foo -> Some foo
        | Foo2505.Bar -> None
