namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9906 =
    | Foo of Foo9905
    | Bar

[<RequireQualifiedAccess>]
module Foo9906 =
    let foo: Foo9906 = Foo9906.Foo Foo9905.foo

    let tryGetFoo (foo: Foo9906) : Foo9905 option =
        match foo with
        | Foo9906.Foo foo -> Some foo
        | Foo9906.Bar -> None
