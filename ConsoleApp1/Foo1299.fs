namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1299 =
    | Foo of Foo1298
    | Bar

[<RequireQualifiedAccess>]
module Foo1299 =
    let foo: Foo1299 = Foo1299.Foo Foo1298.foo

    let tryGetFoo (foo: Foo1299) : Foo1298 option =
        match foo with
        | Foo1299.Foo foo -> Some foo
        | Foo1299.Bar -> None
