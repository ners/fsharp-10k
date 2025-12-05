namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3568 =
    | Foo of Foo3567
    | Bar

[<RequireQualifiedAccess>]
module Foo3568 =
    let foo: Foo3568 = Foo3568.Foo Foo3567.foo

    let tryGetFoo (foo: Foo3568) : Foo3567 option =
        match foo with
        | Foo3568.Foo foo -> Some foo
        | Foo3568.Bar -> None
