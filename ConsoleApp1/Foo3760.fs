namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3760 =
    | Foo of Foo3759
    | Bar

[<RequireQualifiedAccess>]
module Foo3760 =
    let foo: Foo3760 = Foo3760.Foo Foo3759.foo

    let tryGetFoo (foo: Foo3760) : Foo3759 option =
        match foo with
        | Foo3760.Foo foo -> Some foo
        | Foo3760.Bar -> None
