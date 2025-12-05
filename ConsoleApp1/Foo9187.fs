namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9187 =
    | Foo of Foo9186
    | Bar

[<RequireQualifiedAccess>]
module Foo9187 =
    let foo: Foo9187 = Foo9187.Foo Foo9186.foo

    let tryGetFoo (foo: Foo9187) : Foo9186 option =
        match foo with
        | Foo9187.Foo foo -> Some foo
        | Foo9187.Bar -> None
