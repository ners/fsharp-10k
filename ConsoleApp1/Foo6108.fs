namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6108 =
    | Foo of Foo6107
    | Bar

[<RequireQualifiedAccess>]
module Foo6108 =
    let foo: Foo6108 = Foo6108.Foo Foo6107.foo

    let tryGetFoo (foo: Foo6108) : Foo6107 option =
        match foo with
        | Foo6108.Foo foo -> Some foo
        | Foo6108.Bar -> None
