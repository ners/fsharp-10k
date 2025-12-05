namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1395 =
    | Foo of Foo1394
    | Bar

[<RequireQualifiedAccess>]
module Foo1395 =
    let foo: Foo1395 = Foo1395.Foo Foo1394.foo

    let tryGetFoo (foo: Foo1395) : Foo1394 option =
        match foo with
        | Foo1395.Foo foo -> Some foo
        | Foo1395.Bar -> None
