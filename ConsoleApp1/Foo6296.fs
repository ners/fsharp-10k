namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6296 =
    | Foo of Foo6295
    | Bar

[<RequireQualifiedAccess>]
module Foo6296 =
    let foo: Foo6296 = Foo6296.Foo Foo6295.foo

    let tryGetFoo (foo: Foo6296) : Foo6295 option =
        match foo with
        | Foo6296.Foo foo -> Some foo
        | Foo6296.Bar -> None
