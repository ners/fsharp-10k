namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1255 =
    | Foo of Foo1254
    | Bar

[<RequireQualifiedAccess>]
module Foo1255 =
    let foo: Foo1255 = Foo1255.Foo Foo1254.foo

    let tryGetFoo (foo: Foo1255) : Foo1254 option =
        match foo with
        | Foo1255.Foo foo -> Some foo
        | Foo1255.Bar -> None
