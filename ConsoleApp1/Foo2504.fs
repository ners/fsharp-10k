namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2504 =
    | Foo of Foo2503
    | Bar

[<RequireQualifiedAccess>]
module Foo2504 =
    let foo: Foo2504 = Foo2504.Foo Foo2503.foo

    let tryGetFoo (foo: Foo2504) : Foo2503 option =
        match foo with
        | Foo2504.Foo foo -> Some foo
        | Foo2504.Bar -> None
