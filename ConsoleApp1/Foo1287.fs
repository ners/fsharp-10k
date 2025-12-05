namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1287 =
    | Foo of Foo1286
    | Bar

[<RequireQualifiedAccess>]
module Foo1287 =
    let foo: Foo1287 = Foo1287.Foo Foo1286.foo

    let tryGetFoo (foo: Foo1287) : Foo1286 option =
        match foo with
        | Foo1287.Foo foo -> Some foo
        | Foo1287.Bar -> None
