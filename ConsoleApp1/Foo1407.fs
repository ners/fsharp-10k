namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1407 =
    | Foo of Foo1406
    | Bar

[<RequireQualifiedAccess>]
module Foo1407 =
    let foo: Foo1407 = Foo1407.Foo Foo1406.foo

    let tryGetFoo (foo: Foo1407) : Foo1406 option =
        match foo with
        | Foo1407.Foo foo -> Some foo
        | Foo1407.Bar -> None
