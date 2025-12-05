namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo833 =
    | Foo of Foo832
    | Bar

[<RequireQualifiedAccess>]
module Foo833 =
    let foo: Foo833 = Foo833.Foo Foo832.foo

    let tryGetFoo (foo: Foo833) : Foo832 option =
        match foo with
        | Foo833.Foo foo -> Some foo
        | Foo833.Bar -> None
