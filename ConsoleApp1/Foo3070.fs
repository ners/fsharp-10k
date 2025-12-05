namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3070 =
    | Foo of Foo3069
    | Bar

[<RequireQualifiedAccess>]
module Foo3070 =
    let foo: Foo3070 = Foo3070.Foo Foo3069.foo

    let tryGetFoo (foo: Foo3070) : Foo3069 option =
        match foo with
        | Foo3070.Foo foo -> Some foo
        | Foo3070.Bar -> None
