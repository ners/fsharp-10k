namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6774 =
    | Foo of Foo6773
    | Bar

[<RequireQualifiedAccess>]
module Foo6774 =
    let foo: Foo6774 = Foo6774.Foo Foo6773.foo

    let tryGetFoo (foo: Foo6774) : Foo6773 option =
        match foo with
        | Foo6774.Foo foo -> Some foo
        | Foo6774.Bar -> None
