namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2996 =
    | Foo of Foo2995
    | Bar

[<RequireQualifiedAccess>]
module Foo2996 =
    let foo: Foo2996 = Foo2996.Foo Foo2995.foo

    let tryGetFoo (foo: Foo2996) : Foo2995 option =
        match foo with
        | Foo2996.Foo foo -> Some foo
        | Foo2996.Bar -> None
