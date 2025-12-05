namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2807 =
    | Foo of Foo2806
    | Bar

[<RequireQualifiedAccess>]
module Foo2807 =
    let foo: Foo2807 = Foo2807.Foo Foo2806.foo

    let tryGetFoo (foo: Foo2807) : Foo2806 option =
        match foo with
        | Foo2807.Foo foo -> Some foo
        | Foo2807.Bar -> None
