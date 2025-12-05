namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9971 =
    | Foo of Foo9970
    | Bar

[<RequireQualifiedAccess>]
module Foo9971 =
    let foo: Foo9971 = Foo9971.Foo Foo9970.foo

    let tryGetFoo (foo: Foo9971) : Foo9970 option =
        match foo with
        | Foo9971.Foo foo -> Some foo
        | Foo9971.Bar -> None
