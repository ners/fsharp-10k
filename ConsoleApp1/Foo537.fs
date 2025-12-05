namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo537 =
    | Foo of Foo536
    | Bar

[<RequireQualifiedAccess>]
module Foo537 =
    let foo: Foo537 = Foo537.Foo Foo536.foo

    let tryGetFoo (foo: Foo537) : Foo536 option =
        match foo with
        | Foo537.Foo foo -> Some foo
        | Foo537.Bar -> None
