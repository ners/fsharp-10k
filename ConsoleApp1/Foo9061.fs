namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9061 =
    | Foo of Foo9060
    | Bar

[<RequireQualifiedAccess>]
module Foo9061 =
    let foo: Foo9061 = Foo9061.Foo Foo9060.foo

    let tryGetFoo (foo: Foo9061) : Foo9060 option =
        match foo with
        | Foo9061.Foo foo -> Some foo
        | Foo9061.Bar -> None
