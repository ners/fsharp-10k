namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9345 =
    | Foo of Foo9344
    | Bar

[<RequireQualifiedAccess>]
module Foo9345 =
    let foo: Foo9345 = Foo9345.Foo Foo9344.foo

    let tryGetFoo (foo: Foo9345) : Foo9344 option =
        match foo with
        | Foo9345.Foo foo -> Some foo
        | Foo9345.Bar -> None
