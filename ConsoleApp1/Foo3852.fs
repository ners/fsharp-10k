namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3852 =
    | Foo of Foo3851
    | Bar

[<RequireQualifiedAccess>]
module Foo3852 =
    let foo: Foo3852 = Foo3852.Foo Foo3851.foo

    let tryGetFoo (foo: Foo3852) : Foo3851 option =
        match foo with
        | Foo3852.Foo foo -> Some foo
        | Foo3852.Bar -> None
