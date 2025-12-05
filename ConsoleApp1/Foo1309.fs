namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1309 =
    | Foo of Foo1308
    | Bar

[<RequireQualifiedAccess>]
module Foo1309 =
    let foo: Foo1309 = Foo1309.Foo Foo1308.foo

    let tryGetFoo (foo: Foo1309) : Foo1308 option =
        match foo with
        | Foo1309.Foo foo -> Some foo
        | Foo1309.Bar -> None
