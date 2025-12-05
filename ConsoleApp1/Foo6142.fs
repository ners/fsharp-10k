namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6142 =
    | Foo of Foo6141
    | Bar

[<RequireQualifiedAccess>]
module Foo6142 =
    let foo: Foo6142 = Foo6142.Foo Foo6141.foo

    let tryGetFoo (foo: Foo6142) : Foo6141 option =
        match foo with
        | Foo6142.Foo foo -> Some foo
        | Foo6142.Bar -> None
