namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3065 =
    | Foo of Foo3064
    | Bar

[<RequireQualifiedAccess>]
module Foo3065 =
    let foo: Foo3065 = Foo3065.Foo Foo3064.foo

    let tryGetFoo (foo: Foo3065) : Foo3064 option =
        match foo with
        | Foo3065.Foo foo -> Some foo
        | Foo3065.Bar -> None
