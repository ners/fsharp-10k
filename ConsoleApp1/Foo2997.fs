namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2997 =
    | Foo of Foo2996
    | Bar

[<RequireQualifiedAccess>]
module Foo2997 =
    let foo: Foo2997 = Foo2997.Foo Foo2996.foo

    let tryGetFoo (foo: Foo2997) : Foo2996 option =
        match foo with
        | Foo2997.Foo foo -> Some foo
        | Foo2997.Bar -> None
