namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2686 =
    | Foo of Foo2685
    | Bar

[<RequireQualifiedAccess>]
module Foo2686 =
    let foo: Foo2686 = Foo2686.Foo Foo2685.foo

    let tryGetFoo (foo: Foo2686) : Foo2685 option =
        match foo with
        | Foo2686.Foo foo -> Some foo
        | Foo2686.Bar -> None
