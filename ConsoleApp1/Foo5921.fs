namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5921 =
    | Foo of Foo5920
    | Bar

[<RequireQualifiedAccess>]
module Foo5921 =
    let foo: Foo5921 = Foo5921.Foo Foo5920.foo

    let tryGetFoo (foo: Foo5921) : Foo5920 option =
        match foo with
        | Foo5921.Foo foo -> Some foo
        | Foo5921.Bar -> None
