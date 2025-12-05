namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6508 =
    | Foo of Foo6507
    | Bar

[<RequireQualifiedAccess>]
module Foo6508 =
    let foo: Foo6508 = Foo6508.Foo Foo6507.foo

    let tryGetFoo (foo: Foo6508) : Foo6507 option =
        match foo with
        | Foo6508.Foo foo -> Some foo
        | Foo6508.Bar -> None
