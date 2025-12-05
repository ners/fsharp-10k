namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2706 =
    | Foo of Foo2705
    | Bar

[<RequireQualifiedAccess>]
module Foo2706 =
    let foo: Foo2706 = Foo2706.Foo Foo2705.foo

    let tryGetFoo (foo: Foo2706) : Foo2705 option =
        match foo with
        | Foo2706.Foo foo -> Some foo
        | Foo2706.Bar -> None
