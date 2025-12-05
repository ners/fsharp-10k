namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6471 =
    | Foo of Foo6470
    | Bar

[<RequireQualifiedAccess>]
module Foo6471 =
    let foo: Foo6471 = Foo6471.Foo Foo6470.foo

    let tryGetFoo (foo: Foo6471) : Foo6470 option =
        match foo with
        | Foo6471.Foo foo -> Some foo
        | Foo6471.Bar -> None
