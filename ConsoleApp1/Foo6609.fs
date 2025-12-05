namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6609 =
    | Foo of Foo6608
    | Bar

[<RequireQualifiedAccess>]
module Foo6609 =
    let foo: Foo6609 = Foo6609.Foo Foo6608.foo

    let tryGetFoo (foo: Foo6609) : Foo6608 option =
        match foo with
        | Foo6609.Foo foo -> Some foo
        | Foo6609.Bar -> None
