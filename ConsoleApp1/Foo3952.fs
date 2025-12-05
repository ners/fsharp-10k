namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3952 =
    | Foo of Foo3951
    | Bar

[<RequireQualifiedAccess>]
module Foo3952 =
    let foo: Foo3952 = Foo3952.Foo Foo3951.foo

    let tryGetFoo (foo: Foo3952) : Foo3951 option =
        match foo with
        | Foo3952.Foo foo -> Some foo
        | Foo3952.Bar -> None
