namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2090 =
    | Foo of Foo2089
    | Bar

[<RequireQualifiedAccess>]
module Foo2090 =
    let foo: Foo2090 = Foo2090.Foo Foo2089.foo

    let tryGetFoo (foo: Foo2090) : Foo2089 option =
        match foo with
        | Foo2090.Foo foo -> Some foo
        | Foo2090.Bar -> None
