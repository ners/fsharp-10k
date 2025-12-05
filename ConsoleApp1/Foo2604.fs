namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2604 =
    | Foo of Foo2603
    | Bar

[<RequireQualifiedAccess>]
module Foo2604 =
    let foo: Foo2604 = Foo2604.Foo Foo2603.foo

    let tryGetFoo (foo: Foo2604) : Foo2603 option =
        match foo with
        | Foo2604.Foo foo -> Some foo
        | Foo2604.Bar -> None
