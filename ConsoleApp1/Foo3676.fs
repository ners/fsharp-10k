namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3676 =
    | Foo of Foo3675
    | Bar

[<RequireQualifiedAccess>]
module Foo3676 =
    let foo: Foo3676 = Foo3676.Foo Foo3675.foo

    let tryGetFoo (foo: Foo3676) : Foo3675 option =
        match foo with
        | Foo3676.Foo foo -> Some foo
        | Foo3676.Bar -> None
