namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2202 =
    | Foo of Foo2201
    | Bar

[<RequireQualifiedAccess>]
module Foo2202 =
    let foo: Foo2202 = Foo2202.Foo Foo2201.foo

    let tryGetFoo (foo: Foo2202) : Foo2201 option =
        match foo with
        | Foo2202.Foo foo -> Some foo
        | Foo2202.Bar -> None
