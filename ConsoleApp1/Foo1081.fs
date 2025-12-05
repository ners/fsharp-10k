namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1081 =
    | Foo of Foo1080
    | Bar

[<RequireQualifiedAccess>]
module Foo1081 =
    let foo: Foo1081 = Foo1081.Foo Foo1080.foo

    let tryGetFoo (foo: Foo1081) : Foo1080 option =
        match foo with
        | Foo1081.Foo foo -> Some foo
        | Foo1081.Bar -> None
