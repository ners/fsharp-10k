namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3165 =
    | Foo of Foo3164
    | Bar

[<RequireQualifiedAccess>]
module Foo3165 =
    let foo: Foo3165 = Foo3165.Foo Foo3164.foo

    let tryGetFoo (foo: Foo3165) : Foo3164 option =
        match foo with
        | Foo3165.Foo foo -> Some foo
        | Foo3165.Bar -> None
