namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3132 =
    | Foo of Foo3131
    | Bar

[<RequireQualifiedAccess>]
module Foo3132 =
    let foo: Foo3132 = Foo3132.Foo Foo3131.foo

    let tryGetFoo (foo: Foo3132) : Foo3131 option =
        match foo with
        | Foo3132.Foo foo -> Some foo
        | Foo3132.Bar -> None
