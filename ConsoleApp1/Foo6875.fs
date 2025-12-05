namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6875 =
    | Foo of Foo6874
    | Bar

[<RequireQualifiedAccess>]
module Foo6875 =
    let foo: Foo6875 = Foo6875.Foo Foo6874.foo

    let tryGetFoo (foo: Foo6875) : Foo6874 option =
        match foo with
        | Foo6875.Foo foo -> Some foo
        | Foo6875.Bar -> None
