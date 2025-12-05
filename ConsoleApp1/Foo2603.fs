namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2603 =
    | Foo of Foo2602
    | Bar

[<RequireQualifiedAccess>]
module Foo2603 =
    let foo: Foo2603 = Foo2603.Foo Foo2602.foo

    let tryGetFoo (foo: Foo2603) : Foo2602 option =
        match foo with
        | Foo2603.Foo foo -> Some foo
        | Foo2603.Bar -> None
