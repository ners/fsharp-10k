namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1288 =
    | Foo of Foo1287
    | Bar

[<RequireQualifiedAccess>]
module Foo1288 =
    let foo: Foo1288 = Foo1288.Foo Foo1287.foo

    let tryGetFoo (foo: Foo1288) : Foo1287 option =
        match foo with
        | Foo1288.Foo foo -> Some foo
        | Foo1288.Bar -> None
