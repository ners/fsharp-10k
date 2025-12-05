namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1968 =
    | Foo of Foo1967
    | Bar

[<RequireQualifiedAccess>]
module Foo1968 =
    let foo: Foo1968 = Foo1968.Foo Foo1967.foo

    let tryGetFoo (foo: Foo1968) : Foo1967 option =
        match foo with
        | Foo1968.Foo foo -> Some foo
        | Foo1968.Bar -> None
