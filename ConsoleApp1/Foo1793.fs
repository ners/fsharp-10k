namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1793 =
    | Foo of Foo1792
    | Bar

[<RequireQualifiedAccess>]
module Foo1793 =
    let foo: Foo1793 = Foo1793.Foo Foo1792.foo

    let tryGetFoo (foo: Foo1793) : Foo1792 option =
        match foo with
        | Foo1793.Foo foo -> Some foo
        | Foo1793.Bar -> None
