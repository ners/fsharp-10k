namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9035 =
    | Foo of Foo9034
    | Bar

[<RequireQualifiedAccess>]
module Foo9035 =
    let foo: Foo9035 = Foo9035.Foo Foo9034.foo

    let tryGetFoo (foo: Foo9035) : Foo9034 option =
        match foo with
        | Foo9035.Foo foo -> Some foo
        | Foo9035.Bar -> None
