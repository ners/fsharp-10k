namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3785 =
    | Foo of Foo3784
    | Bar

[<RequireQualifiedAccess>]
module Foo3785 =
    let foo: Foo3785 = Foo3785.Foo Foo3784.foo

    let tryGetFoo (foo: Foo3785) : Foo3784 option =
        match foo with
        | Foo3785.Foo foo -> Some foo
        | Foo3785.Bar -> None
