namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9732 =
    | Foo of Foo9731
    | Bar

[<RequireQualifiedAccess>]
module Foo9732 =
    let foo: Foo9732 = Foo9732.Foo Foo9731.foo

    let tryGetFoo (foo: Foo9732) : Foo9731 option =
        match foo with
        | Foo9732.Foo foo -> Some foo
        | Foo9732.Bar -> None
