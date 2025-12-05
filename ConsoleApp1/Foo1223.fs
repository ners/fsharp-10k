namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1223 =
    | Foo of Foo1222
    | Bar

[<RequireQualifiedAccess>]
module Foo1223 =
    let foo: Foo1223 = Foo1223.Foo Foo1222.foo

    let tryGetFoo (foo: Foo1223) : Foo1222 option =
        match foo with
        | Foo1223.Foo foo -> Some foo
        | Foo1223.Bar -> None
