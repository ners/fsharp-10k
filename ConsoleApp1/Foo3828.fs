namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3828 =
    | Foo of Foo3827
    | Bar

[<RequireQualifiedAccess>]
module Foo3828 =
    let foo: Foo3828 = Foo3828.Foo Foo3827.foo

    let tryGetFoo (foo: Foo3828) : Foo3827 option =
        match foo with
        | Foo3828.Foo foo -> Some foo
        | Foo3828.Bar -> None
