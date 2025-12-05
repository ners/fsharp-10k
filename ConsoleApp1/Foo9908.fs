namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9908 =
    | Foo of Foo9907
    | Bar

[<RequireQualifiedAccess>]
module Foo9908 =
    let foo: Foo9908 = Foo9908.Foo Foo9907.foo

    let tryGetFoo (foo: Foo9908) : Foo9907 option =
        match foo with
        | Foo9908.Foo foo -> Some foo
        | Foo9908.Bar -> None
