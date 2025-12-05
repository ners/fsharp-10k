namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6034 =
    | Foo of Foo6033
    | Bar

[<RequireQualifiedAccess>]
module Foo6034 =
    let foo: Foo6034 = Foo6034.Foo Foo6033.foo

    let tryGetFoo (foo: Foo6034) : Foo6033 option =
        match foo with
        | Foo6034.Foo foo -> Some foo
        | Foo6034.Bar -> None
