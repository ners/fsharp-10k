namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo639 =
    | Foo of Foo638
    | Bar

[<RequireQualifiedAccess>]
module Foo639 =
    let foo: Foo639 = Foo639.Foo Foo638.foo

    let tryGetFoo (foo: Foo639) : Foo638 option =
        match foo with
        | Foo639.Foo foo -> Some foo
        | Foo639.Bar -> None
