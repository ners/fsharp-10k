namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2789 =
    | Foo of Foo2788
    | Bar

[<RequireQualifiedAccess>]
module Foo2789 =
    let foo: Foo2789 = Foo2789.Foo Foo2788.foo

    let tryGetFoo (foo: Foo2789) : Foo2788 option =
        match foo with
        | Foo2789.Foo foo -> Some foo
        | Foo2789.Bar -> None
