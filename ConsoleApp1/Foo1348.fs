namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1348 =
    | Foo of Foo1347
    | Bar

[<RequireQualifiedAccess>]
module Foo1348 =
    let foo: Foo1348 = Foo1348.Foo Foo1347.foo

    let tryGetFoo (foo: Foo1348) : Foo1347 option =
        match foo with
        | Foo1348.Foo foo -> Some foo
        | Foo1348.Bar -> None
