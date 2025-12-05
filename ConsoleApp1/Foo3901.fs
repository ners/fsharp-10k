namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3901 =
    | Foo of Foo3900
    | Bar

[<RequireQualifiedAccess>]
module Foo3901 =
    let foo: Foo3901 = Foo3901.Foo Foo3900.foo

    let tryGetFoo (foo: Foo3901) : Foo3900 option =
        match foo with
        | Foo3901.Foo foo -> Some foo
        | Foo3901.Bar -> None
