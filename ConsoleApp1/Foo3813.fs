namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3813 =
    | Foo of Foo3812
    | Bar

[<RequireQualifiedAccess>]
module Foo3813 =
    let foo: Foo3813 = Foo3813.Foo Foo3812.foo

    let tryGetFoo (foo: Foo3813) : Foo3812 option =
        match foo with
        | Foo3813.Foo foo -> Some foo
        | Foo3813.Bar -> None
