namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3064 =
    | Foo of Foo3063
    | Bar

[<RequireQualifiedAccess>]
module Foo3064 =
    let foo: Foo3064 = Foo3064.Foo Foo3063.foo

    let tryGetFoo (foo: Foo3064) : Foo3063 option =
        match foo with
        | Foo3064.Foo foo -> Some foo
        | Foo3064.Bar -> None
