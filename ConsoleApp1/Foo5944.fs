namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5944 =
    | Foo of Foo5943
    | Bar

[<RequireQualifiedAccess>]
module Foo5944 =
    let foo: Foo5944 = Foo5944.Foo Foo5943.foo

    let tryGetFoo (foo: Foo5944) : Foo5943 option =
        match foo with
        | Foo5944.Foo foo -> Some foo
        | Foo5944.Bar -> None
