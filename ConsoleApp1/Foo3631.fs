namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3631 =
    | Foo of Foo3630
    | Bar

[<RequireQualifiedAccess>]
module Foo3631 =
    let foo: Foo3631 = Foo3631.Foo Foo3630.foo

    let tryGetFoo (foo: Foo3631) : Foo3630 option =
        match foo with
        | Foo3631.Foo foo -> Some foo
        | Foo3631.Bar -> None
