namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2967 =
    | Foo of Foo2966
    | Bar

[<RequireQualifiedAccess>]
module Foo2967 =
    let foo: Foo2967 = Foo2967.Foo Foo2966.foo

    let tryGetFoo (foo: Foo2967) : Foo2966 option =
        match foo with
        | Foo2967.Foo foo -> Some foo
        | Foo2967.Bar -> None
