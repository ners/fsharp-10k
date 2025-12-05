namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2201 =
    | Foo of Foo2200
    | Bar

[<RequireQualifiedAccess>]
module Foo2201 =
    let foo: Foo2201 = Foo2201.Foo Foo2200.foo

    let tryGetFoo (foo: Foo2201) : Foo2200 option =
        match foo with
        | Foo2201.Foo foo -> Some foo
        | Foo2201.Bar -> None
