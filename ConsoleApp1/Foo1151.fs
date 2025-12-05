namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1151 =
    | Foo of Foo1150
    | Bar

[<RequireQualifiedAccess>]
module Foo1151 =
    let foo: Foo1151 = Foo1151.Foo Foo1150.foo

    let tryGetFoo (foo: Foo1151) : Foo1150 option =
        match foo with
        | Foo1151.Foo foo -> Some foo
        | Foo1151.Bar -> None
