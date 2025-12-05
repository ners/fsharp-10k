namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1883 =
    | Foo of Foo1882
    | Bar

[<RequireQualifiedAccess>]
module Foo1883 =
    let foo: Foo1883 = Foo1883.Foo Foo1882.foo

    let tryGetFoo (foo: Foo1883) : Foo1882 option =
        match foo with
        | Foo1883.Foo foo -> Some foo
        | Foo1883.Bar -> None
