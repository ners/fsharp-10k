namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3684 =
    | Foo of Foo3683
    | Bar

[<RequireQualifiedAccess>]
module Foo3684 =
    let foo: Foo3684 = Foo3684.Foo Foo3683.foo

    let tryGetFoo (foo: Foo3684) : Foo3683 option =
        match foo with
        | Foo3684.Foo foo -> Some foo
        | Foo3684.Bar -> None
