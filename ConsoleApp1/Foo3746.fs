namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3746 =
    | Foo of Foo3745
    | Bar

[<RequireQualifiedAccess>]
module Foo3746 =
    let foo: Foo3746 = Foo3746.Foo Foo3745.foo

    let tryGetFoo (foo: Foo3746) : Foo3745 option =
        match foo with
        | Foo3746.Foo foo -> Some foo
        | Foo3746.Bar -> None
