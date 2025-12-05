namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9957 =
    | Foo of Foo9956
    | Bar

[<RequireQualifiedAccess>]
module Foo9957 =
    let foo: Foo9957 = Foo9957.Foo Foo9956.foo

    let tryGetFoo (foo: Foo9957) : Foo9956 option =
        match foo with
        | Foo9957.Foo foo -> Some foo
        | Foo9957.Bar -> None
