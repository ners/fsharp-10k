namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1256 =
    | Foo of Foo1255
    | Bar

[<RequireQualifiedAccess>]
module Foo1256 =
    let foo: Foo1256 = Foo1256.Foo Foo1255.foo

    let tryGetFoo (foo: Foo1256) : Foo1255 option =
        match foo with
        | Foo1256.Foo foo -> Some foo
        | Foo1256.Bar -> None
