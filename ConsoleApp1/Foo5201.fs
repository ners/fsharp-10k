namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5201 =
    | Foo of Foo5200
    | Bar

[<RequireQualifiedAccess>]
module Foo5201 =
    let foo: Foo5201 = Foo5201.Foo Foo5200.foo

    let tryGetFoo (foo: Foo5201) : Foo5200 option =
        match foo with
        | Foo5201.Foo foo -> Some foo
        | Foo5201.Bar -> None
