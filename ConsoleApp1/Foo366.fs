namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo366 =
    | Foo of Foo365
    | Bar

[<RequireQualifiedAccess>]
module Foo366 =
    let foo: Foo366 = Foo366.Foo Foo365.foo

    let tryGetFoo (foo: Foo366) : Foo365 option =
        match foo with
        | Foo366.Foo foo -> Some foo
        | Foo366.Bar -> None
