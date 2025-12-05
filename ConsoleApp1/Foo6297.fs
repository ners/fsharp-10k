namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6297 =
    | Foo of Foo6296
    | Bar

[<RequireQualifiedAccess>]
module Foo6297 =
    let foo: Foo6297 = Foo6297.Foo Foo6296.foo

    let tryGetFoo (foo: Foo6297) : Foo6296 option =
        match foo with
        | Foo6297.Foo foo -> Some foo
        | Foo6297.Bar -> None
