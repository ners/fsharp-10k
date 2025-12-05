namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6403 =
    | Foo of Foo6402
    | Bar

[<RequireQualifiedAccess>]
module Foo6403 =
    let foo: Foo6403 = Foo6403.Foo Foo6402.foo

    let tryGetFoo (foo: Foo6403) : Foo6402 option =
        match foo with
        | Foo6403.Foo foo -> Some foo
        | Foo6403.Bar -> None
