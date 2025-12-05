namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6355 =
    | Foo of Foo6354
    | Bar

[<RequireQualifiedAccess>]
module Foo6355 =
    let foo: Foo6355 = Foo6355.Foo Foo6354.foo

    let tryGetFoo (foo: Foo6355) : Foo6354 option =
        match foo with
        | Foo6355.Foo foo -> Some foo
        | Foo6355.Bar -> None
