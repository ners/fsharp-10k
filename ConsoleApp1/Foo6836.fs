namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6836 =
    | Foo of Foo6835
    | Bar

[<RequireQualifiedAccess>]
module Foo6836 =
    let foo: Foo6836 = Foo6836.Foo Foo6835.foo

    let tryGetFoo (foo: Foo6836) : Foo6835 option =
        match foo with
        | Foo6836.Foo foo -> Some foo
        | Foo6836.Bar -> None
