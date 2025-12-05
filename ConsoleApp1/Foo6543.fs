namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6543 =
    | Foo of Foo6542
    | Bar

[<RequireQualifiedAccess>]
module Foo6543 =
    let foo: Foo6543 = Foo6543.Foo Foo6542.foo

    let tryGetFoo (foo: Foo6543) : Foo6542 option =
        match foo with
        | Foo6543.Foo foo -> Some foo
        | Foo6543.Bar -> None
