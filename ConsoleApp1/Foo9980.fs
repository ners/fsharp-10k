namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9980 =
    | Foo of Foo9979
    | Bar

[<RequireQualifiedAccess>]
module Foo9980 =
    let foo: Foo9980 = Foo9980.Foo Foo9979.foo

    let tryGetFoo (foo: Foo9980) : Foo9979 option =
        match foo with
        | Foo9980.Foo foo -> Some foo
        | Foo9980.Bar -> None
