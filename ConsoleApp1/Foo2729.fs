namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2729 =
    | Foo of Foo2728
    | Bar

[<RequireQualifiedAccess>]
module Foo2729 =
    let foo: Foo2729 = Foo2729.Foo Foo2728.foo

    let tryGetFoo (foo: Foo2729) : Foo2728 option =
        match foo with
        | Foo2729.Foo foo -> Some foo
        | Foo2729.Bar -> None
