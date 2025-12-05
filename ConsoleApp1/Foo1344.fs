namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1344 =
    | Foo of Foo1343
    | Bar

[<RequireQualifiedAccess>]
module Foo1344 =
    let foo: Foo1344 = Foo1344.Foo Foo1343.foo

    let tryGetFoo (foo: Foo1344) : Foo1343 option =
        match foo with
        | Foo1344.Foo foo -> Some foo
        | Foo1344.Bar -> None
