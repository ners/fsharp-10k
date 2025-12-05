namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2881 =
    | Foo of Foo2880
    | Bar

[<RequireQualifiedAccess>]
module Foo2881 =
    let foo: Foo2881 = Foo2881.Foo Foo2880.foo

    let tryGetFoo (foo: Foo2881) : Foo2880 option =
        match foo with
        | Foo2881.Foo foo -> Some foo
        | Foo2881.Bar -> None
