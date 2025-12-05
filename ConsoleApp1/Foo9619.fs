namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9619 =
    | Foo of Foo9618
    | Bar

[<RequireQualifiedAccess>]
module Foo9619 =
    let foo: Foo9619 = Foo9619.Foo Foo9618.foo

    let tryGetFoo (foo: Foo9619) : Foo9618 option =
        match foo with
        | Foo9619.Foo foo -> Some foo
        | Foo9619.Bar -> None
