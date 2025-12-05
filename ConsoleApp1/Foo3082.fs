namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3082 =
    | Foo of Foo3081
    | Bar

[<RequireQualifiedAccess>]
module Foo3082 =
    let foo: Foo3082 = Foo3082.Foo Foo3081.foo

    let tryGetFoo (foo: Foo3082) : Foo3081 option =
        match foo with
        | Foo3082.Foo foo -> Some foo
        | Foo3082.Bar -> None
