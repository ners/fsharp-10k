namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1302 =
    | Foo of Foo1301
    | Bar

[<RequireQualifiedAccess>]
module Foo1302 =
    let foo: Foo1302 = Foo1302.Foo Foo1301.foo

    let tryGetFoo (foo: Foo1302) : Foo1301 option =
        match foo with
        | Foo1302.Foo foo -> Some foo
        | Foo1302.Bar -> None
