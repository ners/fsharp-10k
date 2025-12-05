namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6073 =
    | Foo of Foo6072
    | Bar

[<RequireQualifiedAccess>]
module Foo6073 =
    let foo: Foo6073 = Foo6073.Foo Foo6072.foo

    let tryGetFoo (foo: Foo6073) : Foo6072 option =
        match foo with
        | Foo6073.Foo foo -> Some foo
        | Foo6073.Bar -> None
