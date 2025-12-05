namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9559 =
    | Foo of Foo9558
    | Bar

[<RequireQualifiedAccess>]
module Foo9559 =
    let foo: Foo9559 = Foo9559.Foo Foo9558.foo

    let tryGetFoo (foo: Foo9559) : Foo9558 option =
        match foo with
        | Foo9559.Foo foo -> Some foo
        | Foo9559.Bar -> None
