namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1406 =
    | Foo of Foo1405
    | Bar

[<RequireQualifiedAccess>]
module Foo1406 =
    let foo: Foo1406 = Foo1406.Foo Foo1405.foo

    let tryGetFoo (foo: Foo1406) : Foo1405 option =
        match foo with
        | Foo1406.Foo foo -> Some foo
        | Foo1406.Bar -> None
