namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3143 =
    | Foo of Foo3142
    | Bar

[<RequireQualifiedAccess>]
module Foo3143 =
    let foo: Foo3143 = Foo3143.Foo Foo3142.foo

    let tryGetFoo (foo: Foo3143) : Foo3142 option =
        match foo with
        | Foo3143.Foo foo -> Some foo
        | Foo3143.Bar -> None
