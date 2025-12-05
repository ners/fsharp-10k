namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6781 =
    | Foo of Foo6780
    | Bar

[<RequireQualifiedAccess>]
module Foo6781 =
    let foo: Foo6781 = Foo6781.Foo Foo6780.foo

    let tryGetFoo (foo: Foo6781) : Foo6780 option =
        match foo with
        | Foo6781.Foo foo -> Some foo
        | Foo6781.Bar -> None
