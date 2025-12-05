namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6832 =
    | Foo of Foo6831
    | Bar

[<RequireQualifiedAccess>]
module Foo6832 =
    let foo: Foo6832 = Foo6832.Foo Foo6831.foo

    let tryGetFoo (foo: Foo6832) : Foo6831 option =
        match foo with
        | Foo6832.Foo foo -> Some foo
        | Foo6832.Bar -> None
