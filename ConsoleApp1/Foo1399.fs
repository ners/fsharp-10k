namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1399 =
    | Foo of Foo1398
    | Bar

[<RequireQualifiedAccess>]
module Foo1399 =
    let foo: Foo1399 = Foo1399.Foo Foo1398.foo

    let tryGetFoo (foo: Foo1399) : Foo1398 option =
        match foo with
        | Foo1399.Foo foo -> Some foo
        | Foo1399.Bar -> None
