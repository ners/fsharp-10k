namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6212 =
    | Foo of Foo6211
    | Bar

[<RequireQualifiedAccess>]
module Foo6212 =
    let foo: Foo6212 = Foo6212.Foo Foo6211.foo

    let tryGetFoo (foo: Foo6212) : Foo6211 option =
        match foo with
        | Foo6212.Foo foo -> Some foo
        | Foo6212.Bar -> None
