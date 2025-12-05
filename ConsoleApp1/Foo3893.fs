namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3893 =
    | Foo of Foo3892
    | Bar

[<RequireQualifiedAccess>]
module Foo3893 =
    let foo: Foo3893 = Foo3893.Foo Foo3892.foo

    let tryGetFoo (foo: Foo3893) : Foo3892 option =
        match foo with
        | Foo3893.Foo foo -> Some foo
        | Foo3893.Bar -> None
