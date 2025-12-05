namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3820 =
    | Foo of Foo3819
    | Bar

[<RequireQualifiedAccess>]
module Foo3820 =
    let foo: Foo3820 = Foo3820.Foo Foo3819.foo

    let tryGetFoo (foo: Foo3820) : Foo3819 option =
        match foo with
        | Foo3820.Foo foo -> Some foo
        | Foo3820.Bar -> None
