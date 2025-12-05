namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1114 =
    | Foo of Foo1113
    | Bar

[<RequireQualifiedAccess>]
module Foo1114 =
    let foo: Foo1114 = Foo1114.Foo Foo1113.foo

    let tryGetFoo (foo: Foo1114) : Foo1113 option =
        match foo with
        | Foo1114.Foo foo -> Some foo
        | Foo1114.Bar -> None
