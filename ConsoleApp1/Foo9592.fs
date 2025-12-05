namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9592 =
    | Foo of Foo9591
    | Bar

[<RequireQualifiedAccess>]
module Foo9592 =
    let foo: Foo9592 = Foo9592.Foo Foo9591.foo

    let tryGetFoo (foo: Foo9592) : Foo9591 option =
        match foo with
        | Foo9592.Foo foo -> Some foo
        | Foo9592.Bar -> None
