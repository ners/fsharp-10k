namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2152 =
    | Foo of Foo2151
    | Bar

[<RequireQualifiedAccess>]
module Foo2152 =
    let foo: Foo2152 = Foo2152.Foo Foo2151.foo

    let tryGetFoo (foo: Foo2152) : Foo2151 option =
        match foo with
        | Foo2152.Foo foo -> Some foo
        | Foo2152.Bar -> None
