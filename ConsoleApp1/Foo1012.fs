namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1012 =
    | Foo of Foo1011
    | Bar

[<RequireQualifiedAccess>]
module Foo1012 =
    let foo: Foo1012 = Foo1012.Foo Foo1011.foo

    let tryGetFoo (foo: Foo1012) : Foo1011 option =
        match foo with
        | Foo1012.Foo foo -> Some foo
        | Foo1012.Bar -> None
