namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo684 =
    | Foo of Foo683
    | Bar

[<RequireQualifiedAccess>]
module Foo684 =
    let foo: Foo684 = Foo684.Foo Foo683.foo

    let tryGetFoo (foo: Foo684) : Foo683 option =
        match foo with
        | Foo684.Foo foo -> Some foo
        | Foo684.Bar -> None
