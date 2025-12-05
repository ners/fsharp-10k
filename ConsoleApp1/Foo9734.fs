namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9734 =
    | Foo of Foo9733
    | Bar

[<RequireQualifiedAccess>]
module Foo9734 =
    let foo: Foo9734 = Foo9734.Foo Foo9733.foo

    let tryGetFoo (foo: Foo9734) : Foo9733 option =
        match foo with
        | Foo9734.Foo foo -> Some foo
        | Foo9734.Bar -> None
