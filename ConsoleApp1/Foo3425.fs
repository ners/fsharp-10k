namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3425 =
    | Foo of Foo3424
    | Bar

[<RequireQualifiedAccess>]
module Foo3425 =
    let foo: Foo3425 = Foo3425.Foo Foo3424.foo

    let tryGetFoo (foo: Foo3425) : Foo3424 option =
        match foo with
        | Foo3425.Foo foo -> Some foo
        | Foo3425.Bar -> None
