namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2720 =
    | Foo of Foo2719
    | Bar

[<RequireQualifiedAccess>]
module Foo2720 =
    let foo: Foo2720 = Foo2720.Foo Foo2719.foo

    let tryGetFoo (foo: Foo2720) : Foo2719 option =
        match foo with
        | Foo2720.Foo foo -> Some foo
        | Foo2720.Bar -> None
