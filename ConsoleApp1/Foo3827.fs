namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3827 =
    | Foo of Foo3826
    | Bar

[<RequireQualifiedAccess>]
module Foo3827 =
    let foo: Foo3827 = Foo3827.Foo Foo3826.foo

    let tryGetFoo (foo: Foo3827) : Foo3826 option =
        match foo with
        | Foo3827.Foo foo -> Some foo
        | Foo3827.Bar -> None
