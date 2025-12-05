namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2984 =
    | Foo of Foo2983
    | Bar

[<RequireQualifiedAccess>]
module Foo2984 =
    let foo: Foo2984 = Foo2984.Foo Foo2983.foo

    let tryGetFoo (foo: Foo2984) : Foo2983 option =
        match foo with
        | Foo2984.Foo foo -> Some foo
        | Foo2984.Bar -> None
