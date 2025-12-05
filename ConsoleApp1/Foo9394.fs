namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9394 =
    | Foo of Foo9393
    | Bar

[<RequireQualifiedAccess>]
module Foo9394 =
    let foo: Foo9394 = Foo9394.Foo Foo9393.foo

    let tryGetFoo (foo: Foo9394) : Foo9393 option =
        match foo with
        | Foo9394.Foo foo -> Some foo
        | Foo9394.Bar -> None
