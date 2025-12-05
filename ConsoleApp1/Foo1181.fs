namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1181 =
    | Foo of Foo1180
    | Bar

[<RequireQualifiedAccess>]
module Foo1181 =
    let foo: Foo1181 = Foo1181.Foo Foo1180.foo

    let tryGetFoo (foo: Foo1181) : Foo1180 option =
        match foo with
        | Foo1181.Foo foo -> Some foo
        | Foo1181.Bar -> None
