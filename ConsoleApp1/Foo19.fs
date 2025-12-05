namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo19 =
    | Foo of Foo18
    | Bar

[<RequireQualifiedAccess>]
module Foo19 =
    let foo: Foo19 = Foo19.Foo Foo18.foo

    let tryGetFoo (foo: Foo19) : Foo18 option =
        match foo with
        | Foo19.Foo foo -> Some foo
        | Foo19.Bar -> None
