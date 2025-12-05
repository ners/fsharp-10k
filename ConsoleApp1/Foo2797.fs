namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2797 =
    | Foo of Foo2796
    | Bar

[<RequireQualifiedAccess>]
module Foo2797 =
    let foo: Foo2797 = Foo2797.Foo Foo2796.foo

    let tryGetFoo (foo: Foo2797) : Foo2796 option =
        match foo with
        | Foo2797.Foo foo -> Some foo
        | Foo2797.Bar -> None
