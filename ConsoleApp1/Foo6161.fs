namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6161 =
    | Foo of Foo6160
    | Bar

[<RequireQualifiedAccess>]
module Foo6161 =
    let foo: Foo6161 = Foo6161.Foo Foo6160.foo

    let tryGetFoo (foo: Foo6161) : Foo6160 option =
        match foo with
        | Foo6161.Foo foo -> Some foo
        | Foo6161.Bar -> None
