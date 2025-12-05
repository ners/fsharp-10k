namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6899 =
    | Foo of Foo6898
    | Bar

[<RequireQualifiedAccess>]
module Foo6899 =
    let foo: Foo6899 = Foo6899.Foo Foo6898.foo

    let tryGetFoo (foo: Foo6899) : Foo6898 option =
        match foo with
        | Foo6899.Foo foo -> Some foo
        | Foo6899.Bar -> None
