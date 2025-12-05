namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1391 =
    | Foo of Foo1390
    | Bar

[<RequireQualifiedAccess>]
module Foo1391 =
    let foo: Foo1391 = Foo1391.Foo Foo1390.foo

    let tryGetFoo (foo: Foo1391) : Foo1390 option =
        match foo with
        | Foo1391.Foo foo -> Some foo
        | Foo1391.Bar -> None
