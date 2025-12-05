namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3201 =
    | Foo of Foo3200
    | Bar

[<RequireQualifiedAccess>]
module Foo3201 =
    let foo: Foo3201 = Foo3201.Foo Foo3200.foo

    let tryGetFoo (foo: Foo3201) : Foo3200 option =
        match foo with
        | Foo3201.Foo foo -> Some foo
        | Foo3201.Bar -> None
