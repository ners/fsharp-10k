namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9397 =
    | Foo of Foo9396
    | Bar

[<RequireQualifiedAccess>]
module Foo9397 =
    let foo: Foo9397 = Foo9397.Foo Foo9396.foo

    let tryGetFoo (foo: Foo9397) : Foo9396 option =
        match foo with
        | Foo9397.Foo foo -> Some foo
        | Foo9397.Bar -> None
