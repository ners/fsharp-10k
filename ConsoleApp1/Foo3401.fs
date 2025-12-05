namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3401 =
    | Foo of Foo3400
    | Bar

[<RequireQualifiedAccess>]
module Foo3401 =
    let foo: Foo3401 = Foo3401.Foo Foo3400.foo

    let tryGetFoo (foo: Foo3401) : Foo3400 option =
        match foo with
        | Foo3401.Foo foo -> Some foo
        | Foo3401.Bar -> None
