namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1115 =
    | Foo of Foo1114
    | Bar

[<RequireQualifiedAccess>]
module Foo1115 =
    let foo: Foo1115 = Foo1115.Foo Foo1114.foo

    let tryGetFoo (foo: Foo1115) : Foo1114 option =
        match foo with
        | Foo1115.Foo foo -> Some foo
        | Foo1115.Bar -> None
