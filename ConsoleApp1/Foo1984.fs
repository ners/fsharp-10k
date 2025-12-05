namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1984 =
    | Foo of Foo1983
    | Bar

[<RequireQualifiedAccess>]
module Foo1984 =
    let foo: Foo1984 = Foo1984.Foo Foo1983.foo

    let tryGetFoo (foo: Foo1984) : Foo1983 option =
        match foo with
        | Foo1984.Foo foo -> Some foo
        | Foo1984.Bar -> None
