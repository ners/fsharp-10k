namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3777 =
    | Foo of Foo3776
    | Bar

[<RequireQualifiedAccess>]
module Foo3777 =
    let foo: Foo3777 = Foo3777.Foo Foo3776.foo

    let tryGetFoo (foo: Foo3777) : Foo3776 option =
        match foo with
        | Foo3777.Foo foo -> Some foo
        | Foo3777.Bar -> None
