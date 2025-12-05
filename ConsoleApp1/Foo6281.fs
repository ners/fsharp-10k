namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6281 =
    | Foo of Foo6280
    | Bar

[<RequireQualifiedAccess>]
module Foo6281 =
    let foo: Foo6281 = Foo6281.Foo Foo6280.foo

    let tryGetFoo (foo: Foo6281) : Foo6280 option =
        match foo with
        | Foo6281.Foo foo -> Some foo
        | Foo6281.Bar -> None
