namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9898 =
    | Foo of Foo9897
    | Bar

[<RequireQualifiedAccess>]
module Foo9898 =
    let foo: Foo9898 = Foo9898.Foo Foo9897.foo

    let tryGetFoo (foo: Foo9898) : Foo9897 option =
        match foo with
        | Foo9898.Foo foo -> Some foo
        | Foo9898.Bar -> None
