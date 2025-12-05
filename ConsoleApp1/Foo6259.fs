namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6259 =
    | Foo of Foo6258
    | Bar

[<RequireQualifiedAccess>]
module Foo6259 =
    let foo: Foo6259 = Foo6259.Foo Foo6258.foo

    let tryGetFoo (foo: Foo6259) : Foo6258 option =
        match foo with
        | Foo6259.Foo foo -> Some foo
        | Foo6259.Bar -> None
