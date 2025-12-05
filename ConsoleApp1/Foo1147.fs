namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1147 =
    | Foo of Foo1146
    | Bar

[<RequireQualifiedAccess>]
module Foo1147 =
    let foo: Foo1147 = Foo1147.Foo Foo1146.foo

    let tryGetFoo (foo: Foo1147) : Foo1146 option =
        match foo with
        | Foo1147.Foo foo -> Some foo
        | Foo1147.Bar -> None
