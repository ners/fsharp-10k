namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5136 =
    | Foo of Foo5135
    | Bar

[<RequireQualifiedAccess>]
module Foo5136 =
    let foo: Foo5136 = Foo5136.Foo Foo5135.foo

    let tryGetFoo (foo: Foo5136) : Foo5135 option =
        match foo with
        | Foo5136.Foo foo -> Some foo
        | Foo5136.Bar -> None
