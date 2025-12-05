namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9877 =
    | Foo of Foo9876
    | Bar

[<RequireQualifiedAccess>]
module Foo9877 =
    let foo: Foo9877 = Foo9877.Foo Foo9876.foo

    let tryGetFoo (foo: Foo9877) : Foo9876 option =
        match foo with
        | Foo9877.Foo foo -> Some foo
        | Foo9877.Bar -> None
