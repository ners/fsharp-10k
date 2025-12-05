namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6906 =
    | Foo of Foo6905
    | Bar

[<RequireQualifiedAccess>]
module Foo6906 =
    let foo: Foo6906 = Foo6906.Foo Foo6905.foo

    let tryGetFoo (foo: Foo6906) : Foo6905 option =
        match foo with
        | Foo6906.Foo foo -> Some foo
        | Foo6906.Bar -> None
