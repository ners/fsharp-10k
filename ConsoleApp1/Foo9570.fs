namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9570 =
    | Foo of Foo9569
    | Bar

[<RequireQualifiedAccess>]
module Foo9570 =
    let foo: Foo9570 = Foo9570.Foo Foo9569.foo

    let tryGetFoo (foo: Foo9570) : Foo9569 option =
        match foo with
        | Foo9570.Foo foo -> Some foo
        | Foo9570.Bar -> None
