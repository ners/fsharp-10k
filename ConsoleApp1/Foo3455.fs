namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3455 =
    | Foo of Foo3454
    | Bar

[<RequireQualifiedAccess>]
module Foo3455 =
    let foo: Foo3455 = Foo3455.Foo Foo3454.foo

    let tryGetFoo (foo: Foo3455) : Foo3454 option =
        match foo with
        | Foo3455.Foo foo -> Some foo
        | Foo3455.Bar -> None
