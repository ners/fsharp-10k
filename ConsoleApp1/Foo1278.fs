namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1278 =
    | Foo of Foo1277
    | Bar

[<RequireQualifiedAccess>]
module Foo1278 =
    let foo: Foo1278 = Foo1278.Foo Foo1277.foo

    let tryGetFoo (foo: Foo1278) : Foo1277 option =
        match foo with
        | Foo1278.Foo foo -> Some foo
        | Foo1278.Bar -> None
