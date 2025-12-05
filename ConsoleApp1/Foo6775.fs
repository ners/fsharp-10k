namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6775 =
    | Foo of Foo6774
    | Bar

[<RequireQualifiedAccess>]
module Foo6775 =
    let foo: Foo6775 = Foo6775.Foo Foo6774.foo

    let tryGetFoo (foo: Foo6775) : Foo6774 option =
        match foo with
        | Foo6775.Foo foo -> Some foo
        | Foo6775.Bar -> None
