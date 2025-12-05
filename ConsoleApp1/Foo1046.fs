namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1046 =
    | Foo of Foo1045
    | Bar

[<RequireQualifiedAccess>]
module Foo1046 =
    let foo: Foo1046 = Foo1046.Foo Foo1045.foo

    let tryGetFoo (foo: Foo1046) : Foo1045 option =
        match foo with
        | Foo1046.Foo foo -> Some foo
        | Foo1046.Bar -> None
