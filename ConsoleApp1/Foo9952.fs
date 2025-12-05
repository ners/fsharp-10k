namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9952 =
    | Foo of Foo9951
    | Bar

[<RequireQualifiedAccess>]
module Foo9952 =
    let foo: Foo9952 = Foo9952.Foo Foo9951.foo

    let tryGetFoo (foo: Foo9952) : Foo9951 option =
        match foo with
        | Foo9952.Foo foo -> Some foo
        | Foo9952.Bar -> None
