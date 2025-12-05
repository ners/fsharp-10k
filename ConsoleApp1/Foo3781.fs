namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3781 =
    | Foo of Foo3780
    | Bar

[<RequireQualifiedAccess>]
module Foo3781 =
    let foo: Foo3781 = Foo3781.Foo Foo3780.foo

    let tryGetFoo (foo: Foo3781) : Foo3780 option =
        match foo with
        | Foo3781.Foo foo -> Some foo
        | Foo3781.Bar -> None
