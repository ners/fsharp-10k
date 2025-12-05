namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2478 =
    | Foo of Foo2477
    | Bar

[<RequireQualifiedAccess>]
module Foo2478 =
    let foo: Foo2478 = Foo2478.Foo Foo2477.foo

    let tryGetFoo (foo: Foo2478) : Foo2477 option =
        match foo with
        | Foo2478.Foo foo -> Some foo
        | Foo2478.Bar -> None
