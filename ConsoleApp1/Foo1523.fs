namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1523 =
    | Foo of Foo1522
    | Bar

[<RequireQualifiedAccess>]
module Foo1523 =
    let foo: Foo1523 = Foo1523.Foo Foo1522.foo

    let tryGetFoo (foo: Foo1523) : Foo1522 option =
        match foo with
        | Foo1523.Foo foo -> Some foo
        | Foo1523.Bar -> None
