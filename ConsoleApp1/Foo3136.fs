namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3136 =
    | Foo of Foo3135
    | Bar

[<RequireQualifiedAccess>]
module Foo3136 =
    let foo: Foo3136 = Foo3136.Foo Foo3135.foo

    let tryGetFoo (foo: Foo3136) : Foo3135 option =
        match foo with
        | Foo3136.Foo foo -> Some foo
        | Foo3136.Bar -> None
