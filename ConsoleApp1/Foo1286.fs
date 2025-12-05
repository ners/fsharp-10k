namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1286 =
    | Foo of Foo1285
    | Bar

[<RequireQualifiedAccess>]
module Foo1286 =
    let foo: Foo1286 = Foo1286.Foo Foo1285.foo

    let tryGetFoo (foo: Foo1286) : Foo1285 option =
        match foo with
        | Foo1286.Foo foo -> Some foo
        | Foo1286.Bar -> None
