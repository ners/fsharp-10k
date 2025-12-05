namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2568 =
    | Foo of Foo2567
    | Bar

[<RequireQualifiedAccess>]
module Foo2568 =
    let foo: Foo2568 = Foo2568.Foo Foo2567.foo

    let tryGetFoo (foo: Foo2568) : Foo2567 option =
        match foo with
        | Foo2568.Foo foo -> Some foo
        | Foo2568.Bar -> None
