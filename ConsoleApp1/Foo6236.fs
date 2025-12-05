namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6236 =
    | Foo of Foo6235
    | Bar

[<RequireQualifiedAccess>]
module Foo6236 =
    let foo: Foo6236 = Foo6236.Foo Foo6235.foo

    let tryGetFoo (foo: Foo6236) : Foo6235 option =
        match foo with
        | Foo6236.Foo foo -> Some foo
        | Foo6236.Bar -> None
