namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6169 =
    | Foo of Foo6168
    | Bar

[<RequireQualifiedAccess>]
module Foo6169 =
    let foo: Foo6169 = Foo6169.Foo Foo6168.foo

    let tryGetFoo (foo: Foo6169) : Foo6168 option =
        match foo with
        | Foo6169.Foo foo -> Some foo
        | Foo6169.Bar -> None
