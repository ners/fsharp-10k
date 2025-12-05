namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9066 =
    | Foo of Foo9065
    | Bar

[<RequireQualifiedAccess>]
module Foo9066 =
    let foo: Foo9066 = Foo9066.Foo Foo9065.foo

    let tryGetFoo (foo: Foo9066) : Foo9065 option =
        match foo with
        | Foo9066.Foo foo -> Some foo
        | Foo9066.Bar -> None
