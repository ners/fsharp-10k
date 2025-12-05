namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1008 =
    | Foo of Foo1007
    | Bar

[<RequireQualifiedAccess>]
module Foo1008 =
    let foo: Foo1008 = Foo1008.Foo Foo1007.foo

    let tryGetFoo (foo: Foo1008) : Foo1007 option =
        match foo with
        | Foo1008.Foo foo -> Some foo
        | Foo1008.Bar -> None
