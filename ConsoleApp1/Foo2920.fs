namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2920 =
    | Foo of Foo2919
    | Bar

[<RequireQualifiedAccess>]
module Foo2920 =
    let foo: Foo2920 = Foo2920.Foo Foo2919.foo

    let tryGetFoo (foo: Foo2920) : Foo2919 option =
        match foo with
        | Foo2920.Foo foo -> Some foo
        | Foo2920.Bar -> None
