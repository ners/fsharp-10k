namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1504 =
    | Foo of Foo1503
    | Bar

[<RequireQualifiedAccess>]
module Foo1504 =
    let foo: Foo1504 = Foo1504.Foo Foo1503.foo

    let tryGetFoo (foo: Foo1504) : Foo1503 option =
        match foo with
        | Foo1504.Foo foo -> Some foo
        | Foo1504.Bar -> None
