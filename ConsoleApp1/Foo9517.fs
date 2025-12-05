namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9517 =
    | Foo of Foo9516
    | Bar

[<RequireQualifiedAccess>]
module Foo9517 =
    let foo: Foo9517 = Foo9517.Foo Foo9516.foo

    let tryGetFoo (foo: Foo9517) : Foo9516 option =
        match foo with
        | Foo9517.Foo foo -> Some foo
        | Foo9517.Bar -> None
