namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9415 =
    | Foo of Foo9414
    | Bar

[<RequireQualifiedAccess>]
module Foo9415 =
    let foo: Foo9415 = Foo9415.Foo Foo9414.foo

    let tryGetFoo (foo: Foo9415) : Foo9414 option =
        match foo with
        | Foo9415.Foo foo -> Some foo
        | Foo9415.Bar -> None
