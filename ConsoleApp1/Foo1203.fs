namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1203 =
    | Foo of Foo1202
    | Bar

[<RequireQualifiedAccess>]
module Foo1203 =
    let foo: Foo1203 = Foo1203.Foo Foo1202.foo

    let tryGetFoo (foo: Foo1203) : Foo1202 option =
        match foo with
        | Foo1203.Foo foo -> Some foo
        | Foo1203.Bar -> None
