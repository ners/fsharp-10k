namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1078 =
    | Foo of Foo1077
    | Bar

[<RequireQualifiedAccess>]
module Foo1078 =
    let foo: Foo1078 = Foo1078.Foo Foo1077.foo

    let tryGetFoo (foo: Foo1078) : Foo1077 option =
        match foo with
        | Foo1078.Foo foo -> Some foo
        | Foo1078.Bar -> None
