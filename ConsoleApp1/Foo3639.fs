namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3639 =
    | Foo of Foo3638
    | Bar

[<RequireQualifiedAccess>]
module Foo3639 =
    let foo: Foo3639 = Foo3639.Foo Foo3638.foo

    let tryGetFoo (foo: Foo3639) : Foo3638 option =
        match foo with
        | Foo3639.Foo foo -> Some foo
        | Foo3639.Bar -> None
