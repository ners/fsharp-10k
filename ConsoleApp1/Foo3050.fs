namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3050 =
    | Foo of Foo3049
    | Bar

[<RequireQualifiedAccess>]
module Foo3050 =
    let foo: Foo3050 = Foo3050.Foo Foo3049.foo

    let tryGetFoo (foo: Foo3050) : Foo3049 option =
        match foo with
        | Foo3050.Foo foo -> Some foo
        | Foo3050.Bar -> None
