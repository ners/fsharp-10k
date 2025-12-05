namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6356 =
    | Foo of Foo6355
    | Bar

[<RequireQualifiedAccess>]
module Foo6356 =
    let foo: Foo6356 = Foo6356.Foo Foo6355.foo

    let tryGetFoo (foo: Foo6356) : Foo6355 option =
        match foo with
        | Foo6356.Foo foo -> Some foo
        | Foo6356.Bar -> None
