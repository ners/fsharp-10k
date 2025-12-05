namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo638 =
    | Foo of Foo637
    | Bar

[<RequireQualifiedAccess>]
module Foo638 =
    let foo: Foo638 = Foo638.Foo Foo637.foo

    let tryGetFoo (foo: Foo638) : Foo637 option =
        match foo with
        | Foo638.Foo foo -> Some foo
        | Foo638.Bar -> None
