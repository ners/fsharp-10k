namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo968 =
    | Foo of Foo967
    | Bar

[<RequireQualifiedAccess>]
module Foo968 =
    let foo: Foo968 = Foo968.Foo Foo967.foo

    let tryGetFoo (foo: Foo968) : Foo967 option =
        match foo with
        | Foo968.Foo foo -> Some foo
        | Foo968.Bar -> None
