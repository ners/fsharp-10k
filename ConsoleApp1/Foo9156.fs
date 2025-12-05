namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9156 =
    | Foo of Foo9155
    | Bar

[<RequireQualifiedAccess>]
module Foo9156 =
    let foo: Foo9156 = Foo9156.Foo Foo9155.foo

    let tryGetFoo (foo: Foo9156) : Foo9155 option =
        match foo with
        | Foo9156.Foo foo -> Some foo
        | Foo9156.Bar -> None
