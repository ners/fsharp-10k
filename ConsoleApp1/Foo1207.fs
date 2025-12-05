namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1207 =
    | Foo of Foo1206
    | Bar

[<RequireQualifiedAccess>]
module Foo1207 =
    let foo: Foo1207 = Foo1207.Foo Foo1206.foo

    let tryGetFoo (foo: Foo1207) : Foo1206 option =
        match foo with
        | Foo1207.Foo foo -> Some foo
        | Foo1207.Bar -> None
