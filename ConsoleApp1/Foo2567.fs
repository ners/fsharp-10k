namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2567 =
    | Foo of Foo2566
    | Bar

[<RequireQualifiedAccess>]
module Foo2567 =
    let foo: Foo2567 = Foo2567.Foo Foo2566.foo

    let tryGetFoo (foo: Foo2567) : Foo2566 option =
        match foo with
        | Foo2567.Foo foo -> Some foo
        | Foo2567.Bar -> None
