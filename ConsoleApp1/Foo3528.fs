namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3528 =
    | Foo of Foo3527
    | Bar

[<RequireQualifiedAccess>]
module Foo3528 =
    let foo: Foo3528 = Foo3528.Foo Foo3527.foo

    let tryGetFoo (foo: Foo3528) : Foo3527 option =
        match foo with
        | Foo3528.Foo foo -> Some foo
        | Foo3528.Bar -> None
