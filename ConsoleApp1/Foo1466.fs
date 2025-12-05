namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1466 =
    | Foo of Foo1465
    | Bar

[<RequireQualifiedAccess>]
module Foo1466 =
    let foo: Foo1466 = Foo1466.Foo Foo1465.foo

    let tryGetFoo (foo: Foo1466) : Foo1465 option =
        match foo with
        | Foo1466.Foo foo -> Some foo
        | Foo1466.Bar -> None
