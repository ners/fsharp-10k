namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6683 =
    | Foo of Foo6682
    | Bar

[<RequireQualifiedAccess>]
module Foo6683 =
    let foo: Foo6683 = Foo6683.Foo Foo6682.foo

    let tryGetFoo (foo: Foo6683) : Foo6682 option =
        match foo with
        | Foo6683.Foo foo -> Some foo
        | Foo6683.Bar -> None
