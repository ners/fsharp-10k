namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6910 =
    | Foo of Foo6909
    | Bar

[<RequireQualifiedAccess>]
module Foo6910 =
    let foo: Foo6910 = Foo6910.Foo Foo6909.foo

    let tryGetFoo (foo: Foo6910) : Foo6909 option =
        match foo with
        | Foo6910.Foo foo -> Some foo
        | Foo6910.Bar -> None
