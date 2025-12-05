namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3135 =
    | Foo of Foo3134
    | Bar

[<RequireQualifiedAccess>]
module Foo3135 =
    let foo: Foo3135 = Foo3135.Foo Foo3134.foo

    let tryGetFoo (foo: Foo3135) : Foo3134 option =
        match foo with
        | Foo3135.Foo foo -> Some foo
        | Foo3135.Bar -> None
