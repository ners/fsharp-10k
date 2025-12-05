namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9531 =
    | Foo of Foo9530
    | Bar

[<RequireQualifiedAccess>]
module Foo9531 =
    let foo: Foo9531 = Foo9531.Foo Foo9530.foo

    let tryGetFoo (foo: Foo9531) : Foo9530 option =
        match foo with
        | Foo9531.Foo foo -> Some foo
        | Foo9531.Bar -> None
