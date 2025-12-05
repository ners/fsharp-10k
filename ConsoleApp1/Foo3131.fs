namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3131 =
    | Foo of Foo3130
    | Bar

[<RequireQualifiedAccess>]
module Foo3131 =
    let foo: Foo3131 = Foo3131.Foo Foo3130.foo

    let tryGetFoo (foo: Foo3131) : Foo3130 option =
        match foo with
        | Foo3131.Foo foo -> Some foo
        | Foo3131.Bar -> None
