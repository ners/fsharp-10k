namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6275 =
    | Foo of Foo6274
    | Bar

[<RequireQualifiedAccess>]
module Foo6275 =
    let foo: Foo6275 = Foo6275.Foo Foo6274.foo

    let tryGetFoo (foo: Foo6275) : Foo6274 option =
        match foo with
        | Foo6275.Foo foo -> Some foo
        | Foo6275.Bar -> None
