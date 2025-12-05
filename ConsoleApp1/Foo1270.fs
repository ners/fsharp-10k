namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1270 =
    | Foo of Foo1269
    | Bar

[<RequireQualifiedAccess>]
module Foo1270 =
    let foo: Foo1270 = Foo1270.Foo Foo1269.foo

    let tryGetFoo (foo: Foo1270) : Foo1269 option =
        match foo with
        | Foo1270.Foo foo -> Some foo
        | Foo1270.Bar -> None
