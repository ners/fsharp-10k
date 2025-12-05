namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1102 =
    | Foo of Foo1101
    | Bar

[<RequireQualifiedAccess>]
module Foo1102 =
    let foo: Foo1102 = Foo1102.Foo Foo1101.foo

    let tryGetFoo (foo: Foo1102) : Foo1101 option =
        match foo with
        | Foo1102.Foo foo -> Some foo
        | Foo1102.Bar -> None
