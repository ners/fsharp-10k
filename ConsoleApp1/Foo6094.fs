namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6094 =
    | Foo of Foo6093
    | Bar

[<RequireQualifiedAccess>]
module Foo6094 =
    let foo: Foo6094 = Foo6094.Foo Foo6093.foo

    let tryGetFoo (foo: Foo6094) : Foo6093 option =
        match foo with
        | Foo6094.Foo foo -> Some foo
        | Foo6094.Bar -> None
