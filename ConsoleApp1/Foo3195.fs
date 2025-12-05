namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3195 =
    | Foo of Foo3194
    | Bar

[<RequireQualifiedAccess>]
module Foo3195 =
    let foo: Foo3195 = Foo3195.Foo Foo3194.foo

    let tryGetFoo (foo: Foo3195) : Foo3194 option =
        match foo with
        | Foo3195.Foo foo -> Some foo
        | Foo3195.Bar -> None
