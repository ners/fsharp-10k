namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9586 =
    | Foo of Foo9585
    | Bar

[<RequireQualifiedAccess>]
module Foo9586 =
    let foo: Foo9586 = Foo9586.Foo Foo9585.foo

    let tryGetFoo (foo: Foo9586) : Foo9585 option =
        match foo with
        | Foo9586.Foo foo -> Some foo
        | Foo9586.Bar -> None
