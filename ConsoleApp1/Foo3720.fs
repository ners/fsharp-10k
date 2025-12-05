namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3720 =
    | Foo of Foo3719
    | Bar

[<RequireQualifiedAccess>]
module Foo3720 =
    let foo: Foo3720 = Foo3720.Foo Foo3719.foo

    let tryGetFoo (foo: Foo3720) : Foo3719 option =
        match foo with
        | Foo3720.Foo foo -> Some foo
        | Foo3720.Bar -> None
