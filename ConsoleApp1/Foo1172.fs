namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1172 =
    | Foo of Foo1171
    | Bar

[<RequireQualifiedAccess>]
module Foo1172 =
    let foo: Foo1172 = Foo1172.Foo Foo1171.foo

    let tryGetFoo (foo: Foo1172) : Foo1171 option =
        match foo with
        | Foo1172.Foo foo -> Some foo
        | Foo1172.Bar -> None
