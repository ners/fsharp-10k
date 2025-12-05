namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2548 =
    | Foo of Foo2547
    | Bar

[<RequireQualifiedAccess>]
module Foo2548 =
    let foo: Foo2548 = Foo2548.Foo Foo2547.foo

    let tryGetFoo (foo: Foo2548) : Foo2547 option =
        match foo with
        | Foo2548.Foo foo -> Some foo
        | Foo2548.Bar -> None
