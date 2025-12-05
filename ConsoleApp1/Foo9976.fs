namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9976 =
    | Foo of Foo9975
    | Bar

[<RequireQualifiedAccess>]
module Foo9976 =
    let foo: Foo9976 = Foo9976.Foo Foo9975.foo

    let tryGetFoo (foo: Foo9976) : Foo9975 option =
        match foo with
        | Foo9976.Foo foo -> Some foo
        | Foo9976.Bar -> None
