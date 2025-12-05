namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9579 =
    | Foo of Foo9578
    | Bar

[<RequireQualifiedAccess>]
module Foo9579 =
    let foo: Foo9579 = Foo9579.Foo Foo9578.foo

    let tryGetFoo (foo: Foo9579) : Foo9578 option =
        match foo with
        | Foo9579.Foo foo -> Some foo
        | Foo9579.Bar -> None
