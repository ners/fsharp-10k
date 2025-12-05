namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6949 =
    | Foo of Foo6948
    | Bar

[<RequireQualifiedAccess>]
module Foo6949 =
    let foo: Foo6949 = Foo6949.Foo Foo6948.foo

    let tryGetFoo (foo: Foo6949) : Foo6948 option =
        match foo with
        | Foo6949.Foo foo -> Some foo
        | Foo6949.Bar -> None
