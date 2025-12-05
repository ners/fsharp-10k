namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1141 =
    | Foo of Foo1140
    | Bar

[<RequireQualifiedAccess>]
module Foo1141 =
    let foo: Foo1141 = Foo1141.Foo Foo1140.foo

    let tryGetFoo (foo: Foo1141) : Foo1140 option =
        match foo with
        | Foo1141.Foo foo -> Some foo
        | Foo1141.Bar -> None
