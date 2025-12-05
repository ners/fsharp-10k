namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6622 =
    | Foo of Foo6621
    | Bar

[<RequireQualifiedAccess>]
module Foo6622 =
    let foo: Foo6622 = Foo6622.Foo Foo6621.foo

    let tryGetFoo (foo: Foo6622) : Foo6621 option =
        match foo with
        | Foo6622.Foo foo -> Some foo
        | Foo6622.Bar -> None
