namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3677 =
    | Foo of Foo3676
    | Bar

[<RequireQualifiedAccess>]
module Foo3677 =
    let foo: Foo3677 = Foo3677.Foo Foo3676.foo

    let tryGetFoo (foo: Foo3677) : Foo3676 option =
        match foo with
        | Foo3677.Foo foo -> Some foo
        | Foo3677.Bar -> None
