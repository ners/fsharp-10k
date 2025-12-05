namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6857 =
    | Foo of Foo6856
    | Bar

[<RequireQualifiedAccess>]
module Foo6857 =
    let foo: Foo6857 = Foo6857.Foo Foo6856.foo

    let tryGetFoo (foo: Foo6857) : Foo6856 option =
        match foo with
        | Foo6857.Foo foo -> Some foo
        | Foo6857.Bar -> None
