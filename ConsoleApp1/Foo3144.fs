namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3144 =
    | Foo of Foo3143
    | Bar

[<RequireQualifiedAccess>]
module Foo3144 =
    let foo: Foo3144 = Foo3144.Foo Foo3143.foo

    let tryGetFoo (foo: Foo3144) : Foo3143 option =
        match foo with
        | Foo3144.Foo foo -> Some foo
        | Foo3144.Bar -> None
