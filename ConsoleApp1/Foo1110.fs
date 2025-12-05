namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1110 =
    | Foo of Foo1109
    | Bar

[<RequireQualifiedAccess>]
module Foo1110 =
    let foo: Foo1110 = Foo1110.Foo Foo1109.foo

    let tryGetFoo (foo: Foo1110) : Foo1109 option =
        match foo with
        | Foo1110.Foo foo -> Some foo
        | Foo1110.Bar -> None
