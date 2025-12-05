namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo967 =
    | Foo of Foo966
    | Bar

[<RequireQualifiedAccess>]
module Foo967 =
    let foo: Foo967 = Foo967.Foo Foo966.foo

    let tryGetFoo (foo: Foo967) : Foo966 option =
        match foo with
        | Foo967.Foo foo -> Some foo
        | Foo967.Bar -> None
