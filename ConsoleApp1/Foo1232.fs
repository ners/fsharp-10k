namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1232 =
    | Foo of Foo1231
    | Bar

[<RequireQualifiedAccess>]
module Foo1232 =
    let foo: Foo1232 = Foo1232.Foo Foo1231.foo

    let tryGetFoo (foo: Foo1232) : Foo1231 option =
        match foo with
        | Foo1232.Foo foo -> Some foo
        | Foo1232.Bar -> None
