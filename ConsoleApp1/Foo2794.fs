namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2794 =
    | Foo of Foo2793
    | Bar

[<RequireQualifiedAccess>]
module Foo2794 =
    let foo: Foo2794 = Foo2794.Foo Foo2793.foo

    let tryGetFoo (foo: Foo2794) : Foo2793 option =
        match foo with
        | Foo2794.Foo foo -> Some foo
        | Foo2794.Bar -> None
