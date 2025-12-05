namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1007 =
    | Foo of Foo1006
    | Bar

[<RequireQualifiedAccess>]
module Foo1007 =
    let foo: Foo1007 = Foo1007.Foo Foo1006.foo

    let tryGetFoo (foo: Foo1007) : Foo1006 option =
        match foo with
        | Foo1007.Foo foo -> Some foo
        | Foo1007.Bar -> None
