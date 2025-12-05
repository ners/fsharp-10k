namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3081 =
    | Foo of Foo3080
    | Bar

[<RequireQualifiedAccess>]
module Foo3081 =
    let foo: Foo3081 = Foo3081.Foo Foo3080.foo

    let tryGetFoo (foo: Foo3081) : Foo3080 option =
        match foo with
        | Foo3081.Foo foo -> Some foo
        | Foo3081.Bar -> None
