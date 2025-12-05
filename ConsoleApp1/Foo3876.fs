namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3876 =
    | Foo of Foo3875
    | Bar

[<RequireQualifiedAccess>]
module Foo3876 =
    let foo: Foo3876 = Foo3876.Foo Foo3875.foo

    let tryGetFoo (foo: Foo3876) : Foo3875 option =
        match foo with
        | Foo3876.Foo foo -> Some foo
        | Foo3876.Bar -> None
