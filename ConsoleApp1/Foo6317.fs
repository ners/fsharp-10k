namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6317 =
    | Foo of Foo6316
    | Bar

[<RequireQualifiedAccess>]
module Foo6317 =
    let foo: Foo6317 = Foo6317.Foo Foo6316.foo

    let tryGetFoo (foo: Foo6317) : Foo6316 option =
        match foo with
        | Foo6317.Foo foo -> Some foo
        | Foo6317.Bar -> None
