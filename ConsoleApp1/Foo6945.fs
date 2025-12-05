namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6945 =
    | Foo of Foo6944
    | Bar

[<RequireQualifiedAccess>]
module Foo6945 =
    let foo: Foo6945 = Foo6945.Foo Foo6944.foo

    let tryGetFoo (foo: Foo6945) : Foo6944 option =
        match foo with
        | Foo6945.Foo foo -> Some foo
        | Foo6945.Bar -> None
