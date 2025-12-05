namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2501 =
    | Foo of Foo2500
    | Bar

[<RequireQualifiedAccess>]
module Foo2501 =
    let foo: Foo2501 = Foo2501.Foo Foo2500.foo

    let tryGetFoo (foo: Foo2501) : Foo2500 option =
        match foo with
        | Foo2501.Foo foo -> Some foo
        | Foo2501.Bar -> None
