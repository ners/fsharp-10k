namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1142 =
    | Foo of Foo1141
    | Bar

[<RequireQualifiedAccess>]
module Foo1142 =
    let foo: Foo1142 = Foo1142.Foo Foo1141.foo

    let tryGetFoo (foo: Foo1142) : Foo1141 option =
        match foo with
        | Foo1142.Foo foo -> Some foo
        | Foo1142.Bar -> None
