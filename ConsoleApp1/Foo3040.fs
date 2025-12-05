namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3040 =
    | Foo of Foo3039
    | Bar

[<RequireQualifiedAccess>]
module Foo3040 =
    let foo: Foo3040 = Foo3040.Foo Foo3039.foo

    let tryGetFoo (foo: Foo3040) : Foo3039 option =
        match foo with
        | Foo3040.Foo foo -> Some foo
        | Foo3040.Bar -> None
