namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1983 =
    | Foo of Foo1982
    | Bar

[<RequireQualifiedAccess>]
module Foo1983 =
    let foo: Foo1983 = Foo1983.Foo Foo1982.foo

    let tryGetFoo (foo: Foo1983) : Foo1982 option =
        match foo with
        | Foo1983.Foo foo -> Some foo
        | Foo1983.Bar -> None
