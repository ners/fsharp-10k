namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4574 =
    | Foo of Foo4573
    | Bar

[<RequireQualifiedAccess>]
module Foo4574 =
    let foo: Foo4574 = Foo4574.Foo Foo4573.foo

    let tryGetFoo (foo: Foo4574) : Foo4573 option =
        match foo with
        | Foo4574.Foo foo -> Some foo
        | Foo4574.Bar -> None
