namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6858 =
    | Foo of Foo6857
    | Bar

[<RequireQualifiedAccess>]
module Foo6858 =
    let foo: Foo6858 = Foo6858.Foo Foo6857.foo

    let tryGetFoo (foo: Foo6858) : Foo6857 option =
        match foo with
        | Foo6858.Foo foo -> Some foo
        | Foo6858.Bar -> None
