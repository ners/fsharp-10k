namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3798 =
    | Foo of Foo3797
    | Bar

[<RequireQualifiedAccess>]
module Foo3798 =
    let foo: Foo3798 = Foo3798.Foo Foo3797.foo

    let tryGetFoo (foo: Foo3798) : Foo3797 option =
        match foo with
        | Foo3798.Foo foo -> Some foo
        | Foo3798.Bar -> None
