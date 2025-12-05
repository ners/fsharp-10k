namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2130 =
    | Foo of Foo2129
    | Bar

[<RequireQualifiedAccess>]
module Foo2130 =
    let foo: Foo2130 = Foo2130.Foo Foo2129.foo

    let tryGetFoo (foo: Foo2130) : Foo2129 option =
        match foo with
        | Foo2130.Foo foo -> Some foo
        | Foo2130.Bar -> None
