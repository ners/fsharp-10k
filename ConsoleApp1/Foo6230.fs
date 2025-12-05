namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6230 =
    | Foo of Foo6229
    | Bar

[<RequireQualifiedAccess>]
module Foo6230 =
    let foo: Foo6230 = Foo6230.Foo Foo6229.foo

    let tryGetFoo (foo: Foo6230) : Foo6229 option =
        match foo with
        | Foo6230.Foo foo -> Some foo
        | Foo6230.Bar -> None
