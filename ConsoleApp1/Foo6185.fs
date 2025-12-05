namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6185 =
    | Foo of Foo6184
    | Bar

[<RequireQualifiedAccess>]
module Foo6185 =
    let foo: Foo6185 = Foo6185.Foo Foo6184.foo

    let tryGetFoo (foo: Foo6185) : Foo6184 option =
        match foo with
        | Foo6185.Foo foo -> Some foo
        | Foo6185.Bar -> None
