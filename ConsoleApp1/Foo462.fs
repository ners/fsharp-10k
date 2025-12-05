namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo462 =
    | Foo of Foo461
    | Bar

[<RequireQualifiedAccess>]
module Foo462 =
    let foo: Foo462 = Foo462.Foo Foo461.foo

    let tryGetFoo (foo: Foo462) : Foo461 option =
        match foo with
        | Foo462.Foo foo -> Some foo
        | Foo462.Bar -> None
