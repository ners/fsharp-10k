namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9975 =
    | Foo of Foo9974
    | Bar

[<RequireQualifiedAccess>]
module Foo9975 =
    let foo: Foo9975 = Foo9975.Foo Foo9974.foo

    let tryGetFoo (foo: Foo9975) : Foo9974 option =
        match foo with
        | Foo9975.Foo foo -> Some foo
        | Foo9975.Bar -> None
