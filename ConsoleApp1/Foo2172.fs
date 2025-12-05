namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2172 =
    | Foo of Foo2171
    | Bar

[<RequireQualifiedAccess>]
module Foo2172 =
    let foo: Foo2172 = Foo2172.Foo Foo2171.foo

    let tryGetFoo (foo: Foo2172) : Foo2171 option =
        match foo with
        | Foo2172.Foo foo -> Some foo
        | Foo2172.Bar -> None
