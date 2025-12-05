namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6719 =
    | Foo of Foo6718
    | Bar

[<RequireQualifiedAccess>]
module Foo6719 =
    let foo: Foo6719 = Foo6719.Foo Foo6718.foo

    let tryGetFoo (foo: Foo6719) : Foo6718 option =
        match foo with
        | Foo6719.Foo foo -> Some foo
        | Foo6719.Bar -> None
