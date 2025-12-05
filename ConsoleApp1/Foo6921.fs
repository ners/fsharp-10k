namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6921 =
    | Foo of Foo6920
    | Bar

[<RequireQualifiedAccess>]
module Foo6921 =
    let foo: Foo6921 = Foo6921.Foo Foo6920.foo

    let tryGetFoo (foo: Foo6921) : Foo6920 option =
        match foo with
        | Foo6921.Foo foo -> Some foo
        | Foo6921.Bar -> None
