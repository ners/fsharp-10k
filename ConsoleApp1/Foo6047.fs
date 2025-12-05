namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6047 =
    | Foo of Foo6046
    | Bar

[<RequireQualifiedAccess>]
module Foo6047 =
    let foo: Foo6047 = Foo6047.Foo Foo6046.foo

    let tryGetFoo (foo: Foo6047) : Foo6046 option =
        match foo with
        | Foo6047.Foo foo -> Some foo
        | Foo6047.Bar -> None
