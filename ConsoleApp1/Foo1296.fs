namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1296 =
    | Foo of Foo1295
    | Bar

[<RequireQualifiedAccess>]
module Foo1296 =
    let foo: Foo1296 = Foo1296.Foo Foo1295.foo

    let tryGetFoo (foo: Foo1296) : Foo1295 option =
        match foo with
        | Foo1296.Foo foo -> Some foo
        | Foo1296.Bar -> None
