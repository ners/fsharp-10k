namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2631 =
    | Foo of Foo2630
    | Bar

[<RequireQualifiedAccess>]
module Foo2631 =
    let foo: Foo2631 = Foo2631.Foo Foo2630.foo

    let tryGetFoo (foo: Foo2631) : Foo2630 option =
        match foo with
        | Foo2631.Foo foo -> Some foo
        | Foo2631.Bar -> None
