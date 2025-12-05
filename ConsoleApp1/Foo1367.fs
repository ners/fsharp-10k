namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1367 =
    | Foo of Foo1366
    | Bar

[<RequireQualifiedAccess>]
module Foo1367 =
    let foo: Foo1367 = Foo1367.Foo Foo1366.foo

    let tryGetFoo (foo: Foo1367) : Foo1366 option =
        match foo with
        | Foo1367.Foo foo -> Some foo
        | Foo1367.Bar -> None
