namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1101 =
    | Foo of Foo1100
    | Bar

[<RequireQualifiedAccess>]
module Foo1101 =
    let foo: Foo1101 = Foo1101.Foo Foo1100.foo

    let tryGetFoo (foo: Foo1101) : Foo1100 option =
        match foo with
        | Foo1101.Foo foo -> Some foo
        | Foo1101.Bar -> None
