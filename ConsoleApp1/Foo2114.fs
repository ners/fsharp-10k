namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2114 =
    | Foo of Foo2113
    | Bar

[<RequireQualifiedAccess>]
module Foo2114 =
    let foo: Foo2114 = Foo2114.Foo Foo2113.foo

    let tryGetFoo (foo: Foo2114) : Foo2113 option =
        match foo with
        | Foo2114.Foo foo -> Some foo
        | Foo2114.Bar -> None
