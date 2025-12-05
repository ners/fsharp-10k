namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2796 =
    | Foo of Foo2795
    | Bar

[<RequireQualifiedAccess>]
module Foo2796 =
    let foo: Foo2796 = Foo2796.Foo Foo2795.foo

    let tryGetFoo (foo: Foo2796) : Foo2795 option =
        match foo with
        | Foo2796.Foo foo -> Some foo
        | Foo2796.Bar -> None
