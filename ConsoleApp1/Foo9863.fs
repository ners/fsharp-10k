namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9863 =
    | Foo of Foo9862
    | Bar

[<RequireQualifiedAccess>]
module Foo9863 =
    let foo: Foo9863 = Foo9863.Foo Foo9862.foo

    let tryGetFoo (foo: Foo9863) : Foo9862 option =
        match foo with
        | Foo9863.Foo foo -> Some foo
        | Foo9863.Bar -> None
