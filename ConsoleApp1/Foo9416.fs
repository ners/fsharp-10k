namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9416 =
    | Foo of Foo9415
    | Bar

[<RequireQualifiedAccess>]
module Foo9416 =
    let foo: Foo9416 = Foo9416.Foo Foo9415.foo

    let tryGetFoo (foo: Foo9416) : Foo9415 option =
        match foo with
        | Foo9416.Foo foo -> Some foo
        | Foo9416.Bar -> None
