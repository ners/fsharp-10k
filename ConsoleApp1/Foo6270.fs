namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6270 =
    | Foo of Foo6269
    | Bar

[<RequireQualifiedAccess>]
module Foo6270 =
    let foo: Foo6270 = Foo6270.Foo Foo6269.foo

    let tryGetFoo (foo: Foo6270) : Foo6269 option =
        match foo with
        | Foo6270.Foo foo -> Some foo
        | Foo6270.Bar -> None
