namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9760 =
    | Foo of Foo9759
    | Bar

[<RequireQualifiedAccess>]
module Foo9760 =
    let foo: Foo9760 = Foo9760.Foo Foo9759.foo

    let tryGetFoo (foo: Foo9760) : Foo9759 option =
        match foo with
        | Foo9760.Foo foo -> Some foo
        | Foo9760.Bar -> None
