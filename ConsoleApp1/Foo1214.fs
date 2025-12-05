namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1214 =
    | Foo of Foo1213
    | Bar

[<RequireQualifiedAccess>]
module Foo1214 =
    let foo: Foo1214 = Foo1214.Foo Foo1213.foo

    let tryGetFoo (foo: Foo1214) : Foo1213 option =
        match foo with
        | Foo1214.Foo foo -> Some foo
        | Foo1214.Bar -> None
