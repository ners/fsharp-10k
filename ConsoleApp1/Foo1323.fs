namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1323 =
    | Foo of Foo1322
    | Bar

[<RequireQualifiedAccess>]
module Foo1323 =
    let foo: Foo1323 = Foo1323.Foo Foo1322.foo

    let tryGetFoo (foo: Foo1323) : Foo1322 option =
        match foo with
        | Foo1323.Foo foo -> Some foo
        | Foo1323.Bar -> None
