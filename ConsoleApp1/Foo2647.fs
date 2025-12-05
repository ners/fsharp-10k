namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2647 =
    | Foo of Foo2646
    | Bar

[<RequireQualifiedAccess>]
module Foo2647 =
    let foo: Foo2647 = Foo2647.Foo Foo2646.foo

    let tryGetFoo (foo: Foo2647) : Foo2646 option =
        match foo with
        | Foo2647.Foo foo -> Some foo
        | Foo2647.Bar -> None
