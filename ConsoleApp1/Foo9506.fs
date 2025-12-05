namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9506 =
    | Foo of Foo9505
    | Bar

[<RequireQualifiedAccess>]
module Foo9506 =
    let foo: Foo9506 = Foo9506.Foo Foo9505.foo

    let tryGetFoo (foo: Foo9506) : Foo9505 option =
        match foo with
        | Foo9506.Foo foo -> Some foo
        | Foo9506.Bar -> None
