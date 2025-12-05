namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3865 =
    | Foo of Foo3864
    | Bar

[<RequireQualifiedAccess>]
module Foo3865 =
    let foo: Foo3865 = Foo3865.Foo Foo3864.foo

    let tryGetFoo (foo: Foo3865) : Foo3864 option =
        match foo with
        | Foo3865.Foo foo -> Some foo
        | Foo3865.Bar -> None
