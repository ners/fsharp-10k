namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1195 =
    | Foo of Foo1194
    | Bar

[<RequireQualifiedAccess>]
module Foo1195 =
    let foo: Foo1195 = Foo1195.Foo Foo1194.foo

    let tryGetFoo (foo: Foo1195) : Foo1194 option =
        match foo with
        | Foo1195.Foo foo -> Some foo
        | Foo1195.Bar -> None
