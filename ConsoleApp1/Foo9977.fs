namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9977 =
    | Foo of Foo9976
    | Bar

[<RequireQualifiedAccess>]
module Foo9977 =
    let foo: Foo9977 = Foo9977.Foo Foo9976.foo

    let tryGetFoo (foo: Foo9977) : Foo9976 option =
        match foo with
        | Foo9977.Foo foo -> Some foo
        | Foo9977.Bar -> None
