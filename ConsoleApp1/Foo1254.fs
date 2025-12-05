namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1254 =
    | Foo of Foo1253
    | Bar

[<RequireQualifiedAccess>]
module Foo1254 =
    let foo: Foo1254 = Foo1254.Foo Foo1253.foo

    let tryGetFoo (foo: Foo1254) : Foo1253 option =
        match foo with
        | Foo1254.Foo foo -> Some foo
        | Foo1254.Bar -> None
