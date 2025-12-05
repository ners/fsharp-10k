namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1611 =
    | Foo of Foo1610
    | Bar

[<RequireQualifiedAccess>]
module Foo1611 =
    let foo: Foo1611 = Foo1611.Foo Foo1610.foo

    let tryGetFoo (foo: Foo1611) : Foo1610 option =
        match foo with
        | Foo1611.Foo foo -> Some foo
        | Foo1611.Bar -> None
