namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1080 =
    | Foo of Foo1079
    | Bar

[<RequireQualifiedAccess>]
module Foo1080 =
    let foo: Foo1080 = Foo1080.Foo Foo1079.foo

    let tryGetFoo (foo: Foo1080) : Foo1079 option =
        match foo with
        | Foo1080.Foo foo -> Some foo
        | Foo1080.Bar -> None
