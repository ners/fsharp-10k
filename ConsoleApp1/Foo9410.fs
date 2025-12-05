namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9410 =
    | Foo of Foo9409
    | Bar

[<RequireQualifiedAccess>]
module Foo9410 =
    let foo: Foo9410 = Foo9410.Foo Foo9409.foo

    let tryGetFoo (foo: Foo9410) : Foo9409 option =
        match foo with
        | Foo9410.Foo foo -> Some foo
        | Foo9410.Bar -> None
