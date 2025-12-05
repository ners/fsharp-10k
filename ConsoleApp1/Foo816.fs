namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo816 =
    | Foo of Foo815
    | Bar

[<RequireQualifiedAccess>]
module Foo816 =
    let foo: Foo816 = Foo816.Foo Foo815.foo

    let tryGetFoo (foo: Foo816) : Foo815 option =
        match foo with
        | Foo816.Foo foo -> Some foo
        | Foo816.Bar -> None
