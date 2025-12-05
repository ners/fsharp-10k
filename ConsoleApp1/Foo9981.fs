namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9981 =
    | Foo of Foo9980
    | Bar

[<RequireQualifiedAccess>]
module Foo9981 =
    let foo: Foo9981 = Foo9981.Foo Foo9980.foo

    let tryGetFoo (foo: Foo9981) : Foo9980 option =
        match foo with
        | Foo9981.Foo foo -> Some foo
        | Foo9981.Bar -> None
