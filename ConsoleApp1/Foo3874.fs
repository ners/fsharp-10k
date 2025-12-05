namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3874 =
    | Foo of Foo3873
    | Bar

[<RequireQualifiedAccess>]
module Foo3874 =
    let foo: Foo3874 = Foo3874.Foo Foo3873.foo

    let tryGetFoo (foo: Foo3874) : Foo3873 option =
        match foo with
        | Foo3874.Foo foo -> Some foo
        | Foo3874.Bar -> None
