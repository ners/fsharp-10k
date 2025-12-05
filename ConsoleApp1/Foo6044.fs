namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6044 =
    | Foo of Foo6043
    | Bar

[<RequireQualifiedAccess>]
module Foo6044 =
    let foo: Foo6044 = Foo6044.Foo Foo6043.foo

    let tryGetFoo (foo: Foo6044) : Foo6043 option =
        match foo with
        | Foo6044.Foo foo -> Some foo
        | Foo6044.Bar -> None
