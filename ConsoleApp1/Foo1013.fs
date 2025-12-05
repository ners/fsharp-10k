namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1013 =
    | Foo of Foo1012
    | Bar

[<RequireQualifiedAccess>]
module Foo1013 =
    let foo: Foo1013 = Foo1013.Foo Foo1012.foo

    let tryGetFoo (foo: Foo1013) : Foo1012 option =
        match foo with
        | Foo1013.Foo foo -> Some foo
        | Foo1013.Bar -> None
