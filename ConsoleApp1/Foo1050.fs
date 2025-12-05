namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1050 =
    | Foo of Foo1049
    | Bar

[<RequireQualifiedAccess>]
module Foo1050 =
    let foo: Foo1050 = Foo1050.Foo Foo1049.foo

    let tryGetFoo (foo: Foo1050) : Foo1049 option =
        match foo with
        | Foo1050.Foo foo -> Some foo
        | Foo1050.Bar -> None
