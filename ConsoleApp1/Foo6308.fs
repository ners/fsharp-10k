namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6308 =
    | Foo of Foo6307
    | Bar

[<RequireQualifiedAccess>]
module Foo6308 =
    let foo: Foo6308 = Foo6308.Foo Foo6307.foo

    let tryGetFoo (foo: Foo6308) : Foo6307 option =
        match foo with
        | Foo6308.Foo foo -> Some foo
        | Foo6308.Bar -> None
