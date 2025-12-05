namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3235 =
    | Foo of Foo3234
    | Bar

[<RequireQualifiedAccess>]
module Foo3235 =
    let foo: Foo3235 = Foo3235.Foo Foo3234.foo

    let tryGetFoo (foo: Foo3235) : Foo3234 option =
        match foo with
        | Foo3235.Foo foo -> Some foo
        | Foo3235.Bar -> None
