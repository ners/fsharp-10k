namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5259 =
    | Foo of Foo5258
    | Bar

[<RequireQualifiedAccess>]
module Foo5259 =
    let foo: Foo5259 = Foo5259.Foo Foo5258.foo

    let tryGetFoo (foo: Foo5259) : Foo5258 option =
        match foo with
        | Foo5259.Foo foo -> Some foo
        | Foo5259.Bar -> None
