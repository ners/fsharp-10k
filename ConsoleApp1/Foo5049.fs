namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5049 =
    | Foo of Foo5048
    | Bar

[<RequireQualifiedAccess>]
module Foo5049 =
    let foo: Foo5049 = Foo5049.Foo Foo5048.foo

    let tryGetFoo (foo: Foo5049) : Foo5048 option =
        match foo with
        | Foo5049.Foo foo -> Some foo
        | Foo5049.Bar -> None
