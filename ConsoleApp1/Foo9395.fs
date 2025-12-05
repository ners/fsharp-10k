namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9395 =
    | Foo of Foo9394
    | Bar

[<RequireQualifiedAccess>]
module Foo9395 =
    let foo: Foo9395 = Foo9395.Foo Foo9394.foo

    let tryGetFoo (foo: Foo9395) : Foo9394 option =
        match foo with
        | Foo9395.Foo foo -> Some foo
        | Foo9395.Bar -> None
