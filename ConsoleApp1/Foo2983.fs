namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2983 =
    | Foo of Foo2982
    | Bar

[<RequireQualifiedAccess>]
module Foo2983 =
    let foo: Foo2983 = Foo2983.Foo Foo2982.foo

    let tryGetFoo (foo: Foo2983) : Foo2982 option =
        match foo with
        | Foo2983.Foo foo -> Some foo
        | Foo2983.Bar -> None
