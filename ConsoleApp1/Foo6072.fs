namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6072 =
    | Foo of Foo6071
    | Bar

[<RequireQualifiedAccess>]
module Foo6072 =
    let foo: Foo6072 = Foo6072.Foo Foo6071.foo

    let tryGetFoo (foo: Foo6072) : Foo6071 option =
        match foo with
        | Foo6072.Foo foo -> Some foo
        | Foo6072.Bar -> None
