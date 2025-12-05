namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2555 =
    | Foo of Foo2554
    | Bar

[<RequireQualifiedAccess>]
module Foo2555 =
    let foo: Foo2555 = Foo2555.Foo Foo2554.foo

    let tryGetFoo (foo: Foo2555) : Foo2554 option =
        match foo with
        | Foo2555.Foo foo -> Some foo
        | Foo2555.Bar -> None
