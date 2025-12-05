namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3194 =
    | Foo of Foo3193
    | Bar

[<RequireQualifiedAccess>]
module Foo3194 =
    let foo: Foo3194 = Foo3194.Foo Foo3193.foo

    let tryGetFoo (foo: Foo3194) : Foo3193 option =
        match foo with
        | Foo3194.Foo foo -> Some foo
        | Foo3194.Bar -> None
