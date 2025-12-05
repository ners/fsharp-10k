namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2749 =
    | Foo of Foo2748
    | Bar

[<RequireQualifiedAccess>]
module Foo2749 =
    let foo: Foo2749 = Foo2749.Foo Foo2748.foo

    let tryGetFoo (foo: Foo2749) : Foo2748 option =
        match foo with
        | Foo2749.Foo foo -> Some foo
        | Foo2749.Bar -> None
