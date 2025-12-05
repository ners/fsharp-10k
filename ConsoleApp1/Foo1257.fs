namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1257 =
    | Foo of Foo1256
    | Bar

[<RequireQualifiedAccess>]
module Foo1257 =
    let foo: Foo1257 = Foo1257.Foo Foo1256.foo

    let tryGetFoo (foo: Foo1257) : Foo1256 option =
        match foo with
        | Foo1257.Foo foo -> Some foo
        | Foo1257.Bar -> None
