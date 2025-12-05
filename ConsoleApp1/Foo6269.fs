namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6269 =
    | Foo of Foo6268
    | Bar

[<RequireQualifiedAccess>]
module Foo6269 =
    let foo: Foo6269 = Foo6269.Foo Foo6268.foo

    let tryGetFoo (foo: Foo6269) : Foo6268 option =
        match foo with
        | Foo6269.Foo foo -> Some foo
        | Foo6269.Bar -> None
