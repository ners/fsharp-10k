namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9578 =
    | Foo of Foo9577
    | Bar

[<RequireQualifiedAccess>]
module Foo9578 =
    let foo: Foo9578 = Foo9578.Foo Foo9577.foo

    let tryGetFoo (foo: Foo9578) : Foo9577 option =
        match foo with
        | Foo9578.Foo foo -> Some foo
        | Foo9578.Bar -> None
