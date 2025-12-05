namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9868 =
    | Foo of Foo9867
    | Bar

[<RequireQualifiedAccess>]
module Foo9868 =
    let foo: Foo9868 = Foo9868.Foo Foo9867.foo

    let tryGetFoo (foo: Foo9868) : Foo9867 option =
        match foo with
        | Foo9868.Foo foo -> Some foo
        | Foo9868.Bar -> None
