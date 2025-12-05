namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6055 =
    | Foo of Foo6054
    | Bar

[<RequireQualifiedAccess>]
module Foo6055 =
    let foo: Foo6055 = Foo6055.Foo Foo6054.foo

    let tryGetFoo (foo: Foo6055) : Foo6054 option =
        match foo with
        | Foo6055.Foo foo -> Some foo
        | Foo6055.Bar -> None
