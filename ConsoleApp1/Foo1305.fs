namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1305 =
    | Foo of Foo1304
    | Bar

[<RequireQualifiedAccess>]
module Foo1305 =
    let foo: Foo1305 = Foo1305.Foo Foo1304.foo

    let tryGetFoo (foo: Foo1305) : Foo1304 option =
        match foo with
        | Foo1305.Foo foo -> Some foo
        | Foo1305.Bar -> None
