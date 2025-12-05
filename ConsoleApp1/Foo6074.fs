namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6074 =
    | Foo of Foo6073
    | Bar

[<RequireQualifiedAccess>]
module Foo6074 =
    let foo: Foo6074 = Foo6074.Foo Foo6073.foo

    let tryGetFoo (foo: Foo6074) : Foo6073 option =
        match foo with
        | Foo6074.Foo foo -> Some foo
        | Foo6074.Bar -> None
