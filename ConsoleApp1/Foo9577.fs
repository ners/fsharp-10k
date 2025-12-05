namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9577 =
    | Foo of Foo9576
    | Bar

[<RequireQualifiedAccess>]
module Foo9577 =
    let foo: Foo9577 = Foo9577.Foo Foo9576.foo

    let tryGetFoo (foo: Foo9577) : Foo9576 option =
        match foo with
        | Foo9577.Foo foo -> Some foo
        | Foo9577.Bar -> None
