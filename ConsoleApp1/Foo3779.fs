namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3779 =
    | Foo of Foo3778
    | Bar

[<RequireQualifiedAccess>]
module Foo3779 =
    let foo: Foo3779 = Foo3779.Foo Foo3778.foo

    let tryGetFoo (foo: Foo3779) : Foo3778 option =
        match foo with
        | Foo3779.Foo foo -> Some foo
        | Foo3779.Bar -> None
