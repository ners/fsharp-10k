namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6492 =
    | Foo of Foo6491
    | Bar

[<RequireQualifiedAccess>]
module Foo6492 =
    let foo: Foo6492 = Foo6492.Foo Foo6491.foo

    let tryGetFoo (foo: Foo6492) : Foo6491 option =
        match foo with
        | Foo6492.Foo foo -> Some foo
        | Foo6492.Bar -> None
