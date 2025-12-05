namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9974 =
    | Foo of Foo9973
    | Bar

[<RequireQualifiedAccess>]
module Foo9974 =
    let foo: Foo9974 = Foo9974.Foo Foo9973.foo

    let tryGetFoo (foo: Foo9974) : Foo9973 option =
        match foo with
        | Foo9974.Foo foo -> Some foo
        | Foo9974.Bar -> None
