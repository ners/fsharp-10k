namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2641 =
    | Foo of Foo2640
    | Bar

[<RequireQualifiedAccess>]
module Foo2641 =
    let foo: Foo2641 = Foo2641.Foo Foo2640.foo

    let tryGetFoo (foo: Foo2641) : Foo2640 option =
        match foo with
        | Foo2641.Foo foo -> Some foo
        | Foo2641.Bar -> None
