namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3868 =
    | Foo of Foo3867
    | Bar

[<RequireQualifiedAccess>]
module Foo3868 =
    let foo: Foo3868 = Foo3868.Foo Foo3867.foo

    let tryGetFoo (foo: Foo3868) : Foo3867 option =
        match foo with
        | Foo3868.Foo foo -> Some foo
        | Foo3868.Bar -> None
