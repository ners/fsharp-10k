namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9818 =
    | Foo of Foo9817
    | Bar

[<RequireQualifiedAccess>]
module Foo9818 =
    let foo: Foo9818 = Foo9818.Foo Foo9817.foo

    let tryGetFoo (foo: Foo9818) : Foo9817 option =
        match foo with
        | Foo9818.Foo foo -> Some foo
        | Foo9818.Bar -> None
