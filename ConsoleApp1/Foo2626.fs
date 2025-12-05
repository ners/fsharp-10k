namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2626 =
    | Foo of Foo2625
    | Bar

[<RequireQualifiedAccess>]
module Foo2626 =
    let foo: Foo2626 = Foo2626.Foo Foo2625.foo

    let tryGetFoo (foo: Foo2626) : Foo2625 option =
        match foo with
        | Foo2626.Foo foo -> Some foo
        | Foo2626.Bar -> None
