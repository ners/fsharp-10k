namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6043 =
    | Foo of Foo6042
    | Bar

[<RequireQualifiedAccess>]
module Foo6043 =
    let foo: Foo6043 = Foo6043.Foo Foo6042.foo

    let tryGetFoo (foo: Foo6043) : Foo6042 option =
        match foo with
        | Foo6043.Foo foo -> Some foo
        | Foo6043.Bar -> None
